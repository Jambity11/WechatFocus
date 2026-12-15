using System;
using System.Drawing;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class Overlay : Form
    {
        private DiscoverRows visibleRows;
        private Size regionSize;
        internal IntPtr OwnerWindow { get; private set; }

        internal Overlay(IntPtr ownerWindow)
        {
            OwnerWindow = ownerWindow;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.Manual;
        }

        internal bool IsShowing { get { return IsHandleCreated && Native.IsWindowVisible(Handle); } }

        protected override CreateParams CreateParams
        {
            get
            {
                var style = base.CreateParams;
                style.ExStyle |= 0x08000000 | 0x00000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
                style.Parent = OwnerWindow; // For a top-level window this creates an owner, not a child.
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

            IntPtr handle = Handle;
            IntPtr aboveOwner = Native.GetWindow(OwnerWindow, Native.PreviousWindow);
            bool showing = IsShowing;
            // Stay directly above WeChat and behind any other window that covers it.
            if (showing && Bounds == bounds && aboveOwner == handle)
                return;

            uint flags = Native.NoActivate | Native.NoOwnerZOrder;
            if (aboveOwner == handle)
                flags |= Native.NoZOrder;
            if (!showing)
                flags |= Native.ShowWindow;
            Native.SetWindowPos(handle, aboveOwner, bounds.X, bounds.Y, bounds.Width, bounds.Height, flags);
        }

        internal void HideCover()
        {
            if (IsShowing)
                Native.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
                    Native.NoSize | Native.NoMove | Native.NoZOrder | Native.NoActivate | Native.HideWindow);
        }
    }
}
