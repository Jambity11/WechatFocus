using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class Overlay : Form
    {
        internal Overlay()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var style = base.CreateParams;
                style.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
                return style;
            }
        }

        internal void UpdateCover(bool enabled, Rectangle bounds, Color fill)
        {
            if (!enabled)
            {
                Hide();
                return;
            }

            if (BackColor != fill)
                BackColor = fill;
            if (!Visible || Bounds != bounds)
            {
                Native.SetWindowPos(Handle, new IntPtr(-1), bounds.X, bounds.Y, bounds.Width, bounds.Height, 0x0010);
                if (!Visible)
                    Show();
            }
        }
    }
}
