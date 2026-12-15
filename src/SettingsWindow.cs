using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class SettingsWindow : Form
    {
        private readonly SettingsSwitch enabled = new SettingsSwitch("启用遮罩", RowGlyph.None);
        private readonly SettingsSwitch moments = new SettingsSwitch("朋友圈", RowGlyph.Moments);
        private readonly SettingsSwitch channels = new SettingsSwitch("视频号", RowGlyph.Channels);
        private readonly SettingsSwitch search = new SettingsSwitch("搜一搜", RowGlyph.Search);
        private readonly SettingsSwitch games = new SettingsSwitch("游戏", RowGlyph.Games);
        private readonly SettingsSwitch miniPrograms = new SettingsSwitch("小程序", RowGlyph.MiniPrograms);
        private readonly Label saveStatus;
        private readonly Font uiFont = new Font("Microsoft YaHei UI", 10F);
        private readonly Font strongFont = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
        private readonly ToolTip tips = new ToolTip();
        private readonly Bitmap headerIcon;
        private bool refreshing;

        internal SettingsWindow(Icon icon, Preferences preferences, Action saveSettings)
        {
            headerIcon = SettingsStyle.LoadBitmap("WechatFocus.HeaderIcon.png");

            SuspendLayout();
            Text = Program.AppName;
            Icon = icon;
            Font = uiFont;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(324, 354);
            BackColor = SettingsStyle.Page;
            ForeColor = SettingsStyle.Ink;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;

            var header = new Panel
            {
                Bounds = new Rectangle(15, 13, 254, 44), BackColor = SettingsStyle.Frame,
                AccessibleName = Program.AppName
            };
            header.Paint += PaintHeader;
            header.MouseDown += MoveWindow;
            var close = new Button
            {
                AccessibleName = "收起到托盘", FlatStyle = FlatStyle.Flat,
                Bounds = new Rectangle(277, 14, 32, 32),
                BackColor = SettingsStyle.Frame, UseVisualStyleBackColor = false
            };
            close.FlatAppearance.BorderSize = 0;
            close.FlatAppearance.MouseOverBackColor = SettingsStyle.Hover;
            close.Paint += PaintCloseGlyph;
            close.Click += (sender, args) => Hide();
            tips.SetToolTip(close, "收起到托盘");
            SettingsStyle.RoundOnResize(close, 6);
            CancelButton = close;

            var master = new Panel
            {
                Bounds = new Rectangle(15, 67, 294, 47),
                BackColor = SettingsStyle.Master
            };
            SettingsStyle.RoundOnResize(master, 8);
            enabled.Dock = DockStyle.Fill;
            enabled.Font = strongFont;
            master.Controls.Add(enabled);

            var section = new Label
            {
                Text = "遮罩范围", Bounds = new Rectangle(17, 129, 292, 18),
                Font = strongFont, ForeColor = SettingsStyle.Muted
            };
            var entries = new TableLayoutPanel
            {
                Bounds = new Rectangle(15, 151, 294, 186), BackColor = SettingsStyle.Card,
                ColumnCount = 1, RowCount = 5, TabStop = false, Margin = Padding.Empty
            };
            entries.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            SettingsStyle.RoundOnResize(entries, 8);
            SettingsSwitch[] rows = { moments, channels, search, games, miniPrograms };
            for (int index = 0; index < rows.Length; index++)
            {
                entries.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
                rows[index].Dock = DockStyle.Fill;
                rows[index].Margin = Padding.Empty;
                rows[index].Divider = index > 0;
                entries.Controls.Add(rows[index], 0, index);
            }

            saveStatus = new Label
            {
                Text = "本次设置已生效，保存失败。", ForeColor = SettingsStyle.Warning,
                Bounds = new Rectangle(17, 337, 292, 17), Visible = false
            };
            Controls.AddRange(new Control[] { master, entries, header, close, section, saveStatus });
            SettingsStyle.RoundOnResize(this, 9);

            EventHandler changed = (sender, args) =>
            {
                if (refreshing)
                    return;

                preferences.Enabled = enabled.Checked;
                preferences.Moments = moments.Checked;
                preferences.Channels = channels.Checked;
                preferences.Search = search.Checked;
                preferences.Games = games.Checked;
                preferences.MiniPrograms = miniPrograms.Checked;
                saveSettings();
            };
            enabled.CheckedChanged += changed;
            foreach (SettingsSwitch row in rows)
                row.CheckedChanged += changed;
            ResumeLayout(false);
        }

        internal void RefreshValues(Preferences preferences, bool saved)
        {
            refreshing = true;
            enabled.Checked = preferences.Enabled;
            moments.Checked = preferences.Moments;
            channels.Checked = preferences.Channels;
            search.Checked = preferences.Search;
            games.Checked = preferences.Games;
            miniPrograms.Checked = preferences.MiniPrograms;
            moments.Enabled = preferences.Enabled;
            channels.Enabled = preferences.Enabled;
            search.Enabled = preferences.Enabled;
            games.Enabled = preferences.Enabled;
            miniPrograms.Enabled = preferences.Enabled;
            saveStatus.Visible = !saved;
            refreshing = false;
        }

        protected override void OnPaint(PaintEventArgs args)
        {
            base.OnPaint(args);
            float scale = ClientSize.Width / 324F;
            float lineWidth = Math.Max(1F, scale);
            if (ClientSize.Width <= lineWidth || ClientSize.Height <= lineWidth)
                return;

            Graphics graphics = args.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var titleBar = new SolidBrush(SettingsStyle.Frame))
                graphics.FillRectangle(titleBar, 0, 0, ClientSize.Width, 59F * scale);

            var outline = new RectangleF(lineWidth / 2F, lineWidth / 2F,
                ClientSize.Width - lineWidth, ClientSize.Height - lineWidth);
            SettingsStyle.StrokeRounded(graphics, outline, 8.5F * scale, lineWidth, SettingsStyle.Border);
        }

        protected override void OnShown(EventArgs args)
        {
            base.OnShown(args);
            ActiveControl = null;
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

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                tips.Dispose();
                uiFont.Dispose();
                strongFont.Dispose();
                headerIcon.Dispose();
            }
        }

        private void PaintHeader(object sender, PaintEventArgs args)
        {
            var surface = ((Control)sender).ClientRectangle;
            // Lay out the entire header once, using the size WinForms assigned to the panel.
            float scale = Math.Min(surface.Width / 254F, surface.Height / 44F);
            if (scale <= 0)
                return;

            Graphics graphics = args.Graphics;
            GraphicsState state = graphics.Save();
            graphics.ResetTransform();
            graphics.PageUnit = GraphicsUnit.Pixel;
            graphics.PageScale = 1F;
            graphics.SetClip(surface, CombineMode.Intersect);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            var iconBounds = new RectangleF(0, 2F * scale, 40F * scale, 40F * scale);
            var source = new RectangleF(0, 0, headerIcon.Width, headerIcon.Height);
            graphics.DrawImage(headerIcon, iconBounds, source, GraphicsUnit.Pixel);

            float textLeft = 52F * scale;
            float textWidth = surface.Width - textLeft;
            using (var title = new Font(uiFont.FontFamily, 20F * scale, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var ink = new SolidBrush(SettingsStyle.Ink))
            using (var format = new StringFormat
            {
                LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter
            })
            {
                graphics.DrawString(Program.AppName, title, ink,
                    new RectangleF(textLeft, 0, textWidth, surface.Height), format);
            }
            graphics.Restore(state);
        }

        private void MoveWindow(object sender, MouseEventArgs args)
        {
            if (args.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0x00A1, new IntPtr(2), IntPtr.Zero); // WM_NCLBUTTONDOWN, HTCAPTION
            }
        }

        private static void PaintCloseGlyph(object sender, PaintEventArgs args)
        {
            Rectangle bounds = ((Control)sender).ClientRectangle;
            float scale = Math.Min(bounds.Width, bounds.Height) / 32F;
            if (scale <= 0)
                return;

            float centerX = bounds.Width / 2F;
            float centerY = bounds.Height / 2F;
            float arm = 3.25F * scale;
            Graphics graphics = args.Graphics;
            GraphicsState state = graphics.Save();
            graphics.ResetTransform();
            graphics.PageUnit = GraphicsUnit.Pixel;
            graphics.PageScale = 1F;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(SettingsStyle.Muted, 1.25F * scale)
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round
            })
            {
                graphics.DrawLine(pen, centerX - arm, centerY - arm, centerX + arm, centerY + arm);
                graphics.DrawLine(pen, centerX + arm, centerY - arm, centerX - arm, centerY + arm);
            }
            graphics.Restore(state);
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);
    }
}
