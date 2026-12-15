using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal enum RowGlyph { None, Moments, Channels, Search, Games, MiniPrograms }

    internal sealed class SettingsSwitch : CheckBox
    {
        private readonly Bitmap glyphImage;
        private bool hovered;
        internal bool Divider { get; set; }

        internal SettingsSwitch(string label, RowGlyph glyph)
        {
            if (glyph != RowGlyph.None)
                glyphImage = SettingsStyle.LoadBitmap("WechatFocus.RowIcons." + glyph + ".png");
            Text = label;
            AccessibleName = glyph == RowGlyph.None ? label : "遮住" + label;
            AutoSize = false;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs args)
        {
            Graphics graphics = args.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(SettingsStyle.Page);
            using (Region card = Parent.Region == null ? new Region(Parent.ClientRectangle) : Parent.Region.Clone())
            {
                card.Translate(-Left, -Top);
                graphics.SetClip(card, CombineMode.Intersect);
            }
            using (var background = new SolidBrush(hovered && Enabled ? SettingsStyle.Hover : Parent.BackColor))
                graphics.FillRectangle(background, ClientRectangle);

            float scale = graphics.DpiX / 96F;
            float inset = 13F * scale;
            float trackWidth = 34F * scale;
            float trackHeight = 20F * scale;
            float trackLeft = Width - inset - trackWidth;
            float trackTop = (Height - trackHeight) / 2F;
            int labelLeft = (int)(glyphImage == null ? inset : 44F * scale);
            var ink = Enabled ? SettingsStyle.Ink : SettingsStyle.Muted;

            if (Divider)
            {
                using (var line = new Pen(SettingsStyle.Line))
                    graphics.DrawLine(line, inset, 0, Width - inset, 0);
            }

            if (glyphImage != null)
                DrawRowGlyph(graphics, inset, (Height - 24F * scale) / 2F, scale,
                    Enabled ? SettingsStyle.GlyphInk : SettingsStyle.Muted);

            var label = RectangleF.FromLTRB(labelLeft, 0, trackLeft - 8F * scale, Height);
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (var brush = new SolidBrush(ink))
            using (var format = new StringFormat
            {
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            })
                graphics.DrawString(Text, Font, brush, label, format);

            var track = new RectangleF(trackLeft, trackTop, trackWidth, trackHeight);
            Color trackColor = Enabled ? SettingsStyle.Off : SettingsStyle.DisabledOff;
            if (Checked)
                trackColor = Enabled ? SettingsStyle.Accent : SettingsStyle.Paused;
            SettingsStyle.FillRounded(graphics, track, trackHeight / 2F, trackColor);
            float knobSize = 14F * scale;
            float knobLeft = Checked ? track.Right - knobSize - 3F * scale : track.Left + 3F * scale;
            using (var knob = new SolidBrush(Enabled ? SettingsStyle.Knob : SettingsStyle.DisabledKnob))
                graphics.FillEllipse(knob, knobLeft, track.Top + 3F * scale, knobSize, knobSize);

            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(graphics, Rectangle.Inflate(ClientRectangle, -4, -3), ink, Parent.BackColor);
        }

        protected override void OnMouseEnter(EventArgs args)
        {
            base.OnMouseEnter(args);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs args)
        {
            base.OnMouseLeave(args);
            hovered = false;
            Invalidate();
        }

        protected override void OnCheckedChanged(EventArgs args)
        {
            base.OnCheckedChanged(args);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && glyphImage != null)
                glyphImage.Dispose();
        }

        private void DrawRowGlyph(Graphics graphics, float x, float y, float scale, Color color)
        {
            var tile = new RectangleF(x, y, 24F * scale, 24F * scale);
            SettingsStyle.FillRounded(graphics, tile, 5F * scale, SettingsStyle.Glyph);

            var iconBounds = Rectangle.Round(RectangleF.Inflate(tile, -3.5F * scale, -3.5F * scale));
            var tint = new ColorMatrix(new[]
            {
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { color.R / 255F, color.G / 255F, color.B / 255F, 0, 1 }
            });
            using (var attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(tint);
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(glyphImage, iconBounds, 0, 0, glyphImage.Width, glyphImage.Height,
                    GraphicsUnit.Pixel, attributes);
            }
        }
    }

    internal static class SettingsStyle
    {
        internal static readonly Color Page = Tone(0x202021, SystemColors.Window);
        internal static readonly Color Frame = Tone(0x29292A, SystemColors.Window);
        internal static readonly Color Border = Tone(0x464648, SystemColors.WindowText);
        internal static readonly Color Card = Tone(0x2B2B2D, SystemColors.Window);
        internal static readonly Color Master = Tone(0x303032, SystemColors.Window);
        internal static readonly Color Ink = Tone(0xEEEEF0, SystemColors.WindowText);
        internal static readonly Color Muted = Tone(0xABABB0, SystemColors.GrayText);
        internal static readonly Color Accent = Tone(0x07885B, SystemColors.Highlight);
        internal static readonly Color Paused = Tone(0x55565A, SystemColors.GrayText);
        internal static readonly Color Off = Tone(0x57585D, SystemColors.GrayText);
        internal static readonly Color DisabledOff = Tone(0x414247, SystemColors.GrayText);
        internal static readonly Color Knob = Tone(0xFAFAFA, SystemColors.HighlightText);
        internal static readonly Color DisabledKnob = Tone(0xBFC0C4, SystemColors.HighlightText);
        internal static readonly Color Hover = Tone(0x39393B, SystemColors.Control);
        internal static readonly Color Glyph = Tone(0x38383B, SystemColors.Window);
        internal static readonly Color GlyphInk = Tone(0xD5D7DC, SystemColors.WindowText);
        internal static readonly Color Line = Tone(0x38383B, SystemColors.GrayText);
        internal static readonly Color Warning = Tone(0xE9B484, SystemColors.WindowText);

        internal static Bitmap LoadBitmap(string resourceName)
        {
            using (var stream = typeof(SettingsStyle).Assembly.GetManifestResourceStream(resourceName))
            using (var image = Image.FromStream(stream))
                return new Bitmap(image);
        }

        internal static void RoundOnResize(Control control, int radius)
        {
            int initialWidth = control.Width;
            EventHandler round = (sender, args) =>
            {
                if (control.Width <= 0 || control.Height <= 0)
                    return;

                float scale = (float)control.Width / initialWidth;
                using (var path = RoundedPath(control.ClientRectangle, radius * scale))
                    control.Region = new Region(path);
            };
            control.SizeChanged += round;
            round(control, EventArgs.Empty);
        }

        internal static void FillRounded(Graphics graphics, RectangleF bounds, float radius, Color color)
        {
            using (var path = RoundedPath(bounds, radius))
            using (var brush = new SolidBrush(color))
                graphics.FillPath(brush, path);
        }

        internal static void StrokeRounded(Graphics graphics, RectangleF bounds, float radius, float width, Color color)
        {
            using (var path = RoundedPath(bounds, radius))
            using (var pen = new Pen(color, width))
                graphics.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedPath(RectangleF bounds, float radius)
        {
            float diameter = Math.Min(2F * radius, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Color Tone(int rgb, Color highContrast)
        {
            return SystemInformation.HighContrast ? highContrast : Color.FromArgb(unchecked((int)0xFF000000) | rgb);
        }
    }
}
