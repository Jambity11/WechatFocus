using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace WeChatFocus
{
    internal static class Native
    {
        internal const uint ForegroundChanged = 0x0003;
        internal const uint MoveStarted = 0x000A;
        internal const uint MoveEnded = 0x000B;
        internal const uint LocationChanged = 0x800B;
        internal const uint PreviousWindow = 3;
        internal const uint NoSize = 0x0001;
        internal const uint NoMove = 0x0002;
        internal const uint NoZOrder = 0x0004;
        internal const uint NoActivate = 0x0010;
        internal const uint ShowWindow = 0x0040;
        internal const uint HideWindow = 0x0080;
        internal const uint NoOwnerZOrder = 0x0200;

        internal delegate void WindowEvent(IntPtr hook, uint eventType, IntPtr window, int objectId,
            int childId, uint thread, uint time);

        [DllImport("user32.dll")]
        internal static extern IntPtr SetWinEventHook(uint first, uint last, IntPtr module, WindowEvent callback,
            uint processId, uint threadId, uint flags);

        [DllImport("user32.dll")]
        internal static extern bool UnhookWinEvent(IntPtr hook);

        [StructLayout(LayoutKind.Sequential)]
        internal struct Rect { internal int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")]
        internal static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        internal static extern IntPtr GetWindow(IntPtr window, uint command);

        [DllImport("user32.dll")]
        internal static extern bool IsIconic(IntPtr window);

        [DllImport("user32.dll")]
        internal static extern bool IsWindowVisible(IntPtr window);

        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowText(IntPtr window, StringBuilder title, int capacity);

        [DllImport("user32.dll")]
        internal static extern uint GetDpiForWindow(IntPtr window);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out Rect rect, int size);

        internal static bool TryGetVisibleFrame(IntPtr window, out Rectangle frame)
        {
            frame = Rectangle.Empty;
            Rect rect;
            if (!IsWindowVisible(window) || IsIconic(window)
                || DwmGetWindowAttribute(window, 9, out rect, Marshal.SizeOf(typeof(Rect))) != 0)
                return false;

            frame = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
            return frame.Width > 0 && frame.Height > 0;
        }

        [DllImport("user32.dll")]
        internal static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height,
            uint flags);
    }
}
