using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class Overlay : Form
    {
        private DiscoverRows visibleRows;
        private Size regionSize;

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

        internal void UpdateCover(DiscoverRows selected, Rectangle bounds, Color fill)
        {
            if (selected != visibleRows || bounds.Size != regionSize)
            {
                var nextRegion = new Region();
                nextRegion.MakeEmpty();
                for (int row = 0; row < 5; row++)
                {
                    if ((selected & (DiscoverRows)(1 << row)) != 0)
                    {
                        int top = bounds.Height * row / 5;
                        int bottom = bounds.Height * (row + 1) / 5;
                        nextRegion.Union(new Rectangle(0, top, bounds.Width, bottom - top));
                    }
                }
                Region = nextRegion;
                visibleRows = selected;
                regionSize = bounds.Size;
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
