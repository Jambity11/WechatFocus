using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal static class Program
    {
        internal const string AppName = "WechatFocus";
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
                        MessageBox.Show("请先在系统托盘退出正在运行的旧版。", AppName);
                    else
                        settingsRequested.Set();
                    return;
                }

                using (var iconStream = typeof(Program).Assembly.GetManifestResourceStream("WechatFocus.App.ico"))
                using (var icon = new Icon(iconStream))
                using (var app = new FocusApp(icon, settingsRequested))
                    Application.Run(app);
            }
        }
    }
}
