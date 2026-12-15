using System;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class FocusApp : ApplicationContext
    {
        private readonly Preferences preferences = Preferences.Read();
        private readonly NotifyIcon tray;
        private readonly ContextMenuStrip menu = new ContextMenuStrip();
        private readonly ToolStripMenuItem toggle;
        private readonly SettingsWindow settings;
        private readonly EventWaitHandle settingsRequested;
        private readonly Overlay overlay = new Overlay();
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 100 };
        private readonly DiscoverPage discover = new DiscoverPage();
        private readonly Native.WindowEvent windowEvent;
        private readonly IntPtr[] windowHooks;
        private IntPtr lastWindow;
        private IntPtr movingWindow;
        private uint lastProcess;
        private bool isWeChat;
        private bool settingsSaved = true;

        internal FocusApp(Icon icon, EventWaitHandle settingsRequested)
        {
            this.settingsRequested = settingsRequested;
            settings = new SettingsWindow(icon, preferences, SaveSettings);

            menu.Items.Add("打开设置", null, (sender, args) => ShowSettings());
            toggle = new ToolStripMenuItem("", null, (sender, args) =>
            {
                preferences.Enabled = !preferences.Enabled;
                SaveSettings();
            });
            menu.Items.Add(toggle);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("退出", null, (sender, args) => ExitThread());
            tray = new NotifyIcon { Icon = icon, ContextMenuStrip = menu, Visible = true };
            tray.DoubleClick += (sender, args) => ShowSettings();

            RefreshControls();
            ShowSettings();
            windowEvent = OnWindowEvent;
            windowHooks = new[]
            {
                Native.SetWinEventHook(Native.ForegroundChanged, Native.ForegroundChanged, IntPtr.Zero, windowEvent, 0, 0, 0),
                Native.SetWinEventHook(Native.MoveStarted, Native.MoveEnded, IntPtr.Zero, windowEvent, 0, 0, 0),
                Native.SetWinEventHook(Native.LocationChanged, Native.LocationChanged, IntPtr.Zero, windowEvent, 0, 0, 0)
            };
            timer.Tick += Tick;
            timer.Start();
        }

        private void ShowSettings()
        {
            if (settings.WindowState == FormWindowState.Minimized)
                settings.WindowState = FormWindowState.Normal;
            settings.Show();
            settings.Activate();
        }

        private void SaveSettings()
        {
            settingsSaved = preferences.TrySave();
            RefreshControls();
            RefreshOverlay();
        }

        private void RefreshControls()
        {
            toggle.Text = preferences.Enabled ? "暂停遮罩" : "恢复遮罩";
            tray.Text = "微信专注" + (preferences.Enabled ? "" : "（已暂停）");
            settings.RefreshValues(preferences, settingsSaved);
        }

        private void Tick(object sender, EventArgs args)
        {
            if (settingsRequested.WaitOne(0))
                ShowSettings();
            RefreshOverlay();
        }

        private void RefreshOverlay()
        {
            DiscoverRows selected = preferences.SelectedRows;
            Rectangle rows;
            Color background;
            IntPtr window = Native.GetForegroundWindow();
            if (preferences.Enabled && selected != DiscoverRows.None && window != movingWindow
                && IsWeChatMainWindow(window) && discover.TryLocate(window, overlay.Visible, out rows, out background)
                && window == Native.GetForegroundWindow())
            {
                overlay.UpdateCover(selected, rows, background);
                return;
            }
            overlay.Hide();
        }

        private void OnWindowEvent(IntPtr hook, uint type, IntPtr window, int objectId, int childId,
            uint thread, uint time)
        {
            if (type == Native.ForegroundChanged)
            {
                if (movingWindow != window)
                    movingWindow = IntPtr.Zero;
                overlay.Hide();
                RefreshOverlay();
                return;
            }

            if (objectId != 0 || childId != 0 || window == IntPtr.Zero || window != Native.GetForegroundWindow())
                return;

            if (type == Native.MoveStarted && IsWeChatMainWindow(window))
            {
                movingWindow = window;
                overlay.Hide();
            }
            else if (type == Native.MoveEnded && movingWindow == window)
            {
                movingWindow = IntPtr.Zero;
                RefreshOverlay();
            }
            else if (type == Native.LocationChanged && movingWindow == IntPtr.Zero && IsWeChatMainWindow(window))
            {
                // Check again after maximize, restore, or a move outside the mouse drag loop.
                overlay.Hide();
                RefreshOverlay();
            }
        }

        private bool IsWeChatMainWindow(IntPtr window)
        {
            if (window == IntPtr.Zero)
                return false;

            uint process;
            Native.GetWindowThreadProcessId(window, out process);
            if (window == lastWindow && process == lastProcess)
                return isWeChat;

            lastWindow = window;
            lastProcess = process;
            isWeChat = false;
            discover.Reset();

            var title = new StringBuilder(32);
            Native.GetWindowText(window, title, title.Capacity);
            if (title.ToString() != "微信" && title.ToString() != "WeChat")
                return false;

            try
            {
                using (var owner = Process.GetProcessById((int)process))
                    isWeChat = owner.ProcessName.Equals("Weixin", StringComparison.OrdinalIgnoreCase);
            }
            catch (ArgumentException) { }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
            return isWeChat;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                foreach (IntPtr hook in windowHooks)
                {
                    if (hook != IntPtr.Zero)
                        Native.UnhookWinEvent(hook);
                }
                tray.Dispose();
                menu.Dispose();
                settings.Dispose();
                overlay.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
