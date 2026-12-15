using System;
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
        internal static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowText(IntPtr window, StringBuilder title, int capacity);

        [DllImport("user32.dll")]
        internal static extern uint GetDpiForWindow(IntPtr window);

        [DllImport("dwmapi.dll")]
        internal static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out Rect rect, int size);

        [DllImport("user32.dll")]
        internal static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height,
            uint flags);
    }
}
