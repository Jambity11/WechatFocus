using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class SettingsWindow : Form
    {
        private readonly CheckBox enabled = new CheckBox { Text = "启用遮罩", AutoSize = true };
        private readonly CheckBox moments = new CheckBox { Text = "遮住朋友圈", AutoSize = true };
        private readonly CheckBox channels = new CheckBox { Text = "遮住视频号", AutoSize = true };
        private readonly Label saveStatus = new Label
        {
            AutoSize = true,
            ForeColor = SystemColors.HotTrack,
            Margin = new Padding(0, 8, 0, 0),
            Visible = false
        };
        private bool refreshing;

        internal SettingsWindow(Icon icon, Action<bool, bool, bool> changeSettings)
        {
            Text = "微信专注";
            Icon = icon;
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(24),
                Dock = DockStyle.Fill
            };

            var title = new Label
            {
                Text = "发现页遮罩",
                Font = new Font(Font.FontFamily, 16, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };
            var description = new Label
            {
                Text = "打开电脑版微信的「发现」页时，遮住下方勾选的入口。",
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 20)
            };
            enabled.Margin = new Padding(0, 0, 0, 8);
            moments.Margin = new Padding(18, 4, 0, 4);
            channels.Margin = new Padding(18, 4, 0, 4);

            var close = new Button
            {
                Text = "收起到托盘",
                AutoSize = true,
                Padding = new Padding(10, 3, 10, 3),
                Anchor = AnchorStyles.Right,
                Margin = new Padding(0, 20, 0, 0),
                DialogResult = DialogResult.Cancel
            };
            close.Click += (sender, args) => Hide();
            CancelButton = close;

            layout.Controls.Add(title);
            layout.Controls.Add(description);
            layout.Controls.Add(enabled);
            layout.Controls.Add(moments);
            layout.Controls.Add(channels);
            layout.Controls.Add(saveStatus);
            layout.Controls.Add(close);
            Controls.Add(layout);

            EventHandler changed = (sender, args) =>
            {
                if (!refreshing)
                    changeSettings(enabled.Checked, moments.Checked, channels.Checked);
            };
            enabled.CheckedChanged += changed;
            moments.CheckedChanged += changed;
            channels.CheckedChanged += changed;
        }

        internal void RefreshValues(Preferences preferences, bool saved)
        {
            refreshing = true;
            enabled.Checked = preferences.Enabled;
            moments.Checked = preferences.Moments;
            channels.Checked = preferences.Channels;
            moments.Enabled = preferences.Enabled;
            channels.Enabled = preferences.Enabled;
            saveStatus.Text = "设置已生效，但下次启动时可能需要重新选择。";
            saveStatus.Visible = !saved;
            refreshing = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs args)
        {
            if (args.CloseReason == CloseReason.UserClosing)
            {
                args.Cancel = true;
                Hide();
            }
            base.OnFormClosing(args);
        }
    }
}
