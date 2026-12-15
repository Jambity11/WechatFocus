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
        private readonly Overlay moments = new Overlay();
        private readonly Overlay channels = new Overlay();
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 100 };
        private readonly DiscoverPage discover = new DiscoverPage();
        private IntPtr lastWindow;
        private uint lastProcess;
        private bool isWeChat;
        private bool settingsSaved = true;

        internal FocusApp(Icon icon, EventWaitHandle settingsRequested)
        {
            this.settingsRequested = settingsRequested;
            settings = new SettingsWindow(icon, ApplySettings);

            menu.Items.Add("打开设置", null, (sender, args) => ShowSettings());
            toggle = new ToolStripMenuItem("", null, (sender, args) =>
                ApplySettings(!preferences.Enabled, preferences.Moments, preferences.Channels));
            menu.Items.Add(toggle);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("退出", null, (sender, args) => ExitThread());
            tray = new NotifyIcon { Icon = icon, ContextMenuStrip = menu, Visible = true };
            tray.DoubleClick += (sender, args) => ShowSettings();

            RefreshControls();
            ShowSettings();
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

        private void ApplySettings(bool enabled, bool coverMoments, bool coverChannels)
        {
            preferences.Enabled = enabled;
            preferences.Moments = coverMoments;
            preferences.Channels = coverChannels;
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
            Rectangle rows;
            Color background;
            IntPtr window = Native.GetForegroundWindow();
            if (preferences.Enabled && (preferences.Moments || preferences.Channels)
                && IsWeChatMainWindow(window) && discover.TryLocate(window, out rows, out background)
                && window == Native.GetForegroundWindow())
            {
                int midpoint = rows.Top + rows.Height / 2;
                moments.UpdateCover(preferences.Moments,
                    Rectangle.FromLTRB(rows.Left, rows.Top, rows.Right, midpoint), background);
                channels.UpdateCover(preferences.Channels,
                    Rectangle.FromLTRB(rows.Left, midpoint, rows.Right, rows.Bottom), background);
                return;
            }

            moments.Hide();
            channels.Hide();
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
                tray.Dispose();
                menu.Dispose();
                settings.Dispose();
                moments.Dispose();
                channels.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
