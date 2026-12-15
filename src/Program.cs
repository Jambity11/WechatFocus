using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal static class Program
    {
        private const string InstanceName = @"Local\WeChatFocus-MomentsChannels";
        private const string ShowSettingsEvent = @"Local\WeChatFocus-ShowSettings";

        [STAThread]
        private static void Main()
        {
            Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); // Per-monitor DPI awareness v2.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool first;
            bool createdEvent;
            using (var settingsRequested = new EventWaitHandle(false, EventResetMode.AutoReset, ShowSettingsEvent, out createdEvent))
            using (var instance = new Mutex(true, InstanceName, out first))
            {
                if (!first)
                {
                    // The original prototype shares the mutex but does not listen for this event.
                    if (createdEvent)
                        MessageBox.Show("请先在系统托盘退出正在运行的微信专注遮罩。", "微信专注");
                    else
                        settingsRequested.Set();
                    return;
                }

                using (Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? (Icon)SystemIcons.Application.Clone())
                using (var app = new FocusApp(icon, settingsRequested))
                    Application.Run(app);
            }
        }
    }
}
