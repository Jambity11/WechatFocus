using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WeChatFocus
{
    internal sealed class DiscoverPage
    {
        private static readonly double[] ScaleOptions = { 1.0, 1.25, 1.5, 1.75, 2.0, 2.25, 2.5, 3.0 };
        // Positions in the 96-DPI layout. Three visible icons identify Discover.
        private static readonly Rectangle IconArea = Rectangle.FromLTRB(19, 185, 98, 309);
        private double knownScale;
        private uint lastDpi;
        private DateTime nextScaleSearch;

        internal void Reset()
        {
            knownScale = 0;
            nextScaleSearch = DateTime.MinValue;
        }

        internal bool TryLocate(IntPtr window, bool overlayVisible, out Rectangle bounds, out Color background)
        {
            bounds = Rectangle.Empty;
            background = Color.Empty;
            Native.Rect frame;
            if (Native.DwmGetWindowAttribute(window, 9, out frame, Marshal.SizeOf(typeof(Native.Rect))) != 0)
                return false;

            uint dpi = Native.GetDpiForWindow(window);
            if (dpi != lastDpi)
            {
                lastDpi = dpi;
                Reset();
            }

            double preferredScale = knownScale > 0 ? knownScale : dpi / 96.0;
            if (TryReadLayout(frame, preferredScale, overlayVisible && knownScale > 0, out bounds, out background))
            {
                knownScale = preferredScale;
                return true;
            }

            DateTime now = DateTime.UtcNow;
            if (knownScale > 0 || now < nextScaleSearch)
                return false;

            nextScaleSearch = now.AddSeconds(1);
            foreach (double scale in ScaleOptions)
            {
                if (scale != preferredScale && TryReadLayout(frame, scale, false, out bounds, out background))
                {
                    knownScale = scale;
                    return true;
                }
            }
            return false;
        }

        private static bool TryReadLayout(Native.Rect frame, double scale, bool overlayVisible,
            out Rectangle bounds, out Color background)
        {
            bounds = Rectangle.Empty;
            background = Color.Empty;
            var origin = new Point(frame.Left, frame.Top);
            if (scale <= 0 || origin.X + Px(176, scale) >= frame.Right || origin.Y + Px(330, scale) >= frame.Bottom)
                return false;

            var icons = new Rectangle(origin.X + Px(IconArea.X, scale), origin.Y + Px(IconArea.Y, scale),
                Px(IconArea.Width, scale), Px(IconArea.Height, scale));
            Rectangle desktop = SystemInformation.VirtualScreen;
            if (!desktop.Contains(icons))
                return false;

            try
            {
                using (var sample = new Bitmap(icons.Width, icons.Height))
                {
                    using (var graphics = Graphics.FromImage(sample))
                        graphics.CopyFromScreen(icons.Location, Point.Empty, icons.Size);

                // The search and mini-program icons may themselves be covered now.
                if (overlayVisible ? !HasDiscoverCompass(sample, scale) : !HasPageMarkers(sample, scale))
                        return false;
                }

                int left = origin.X + Px(61, scale);
                int stripX = origin.X + Px(150, scale);
                int stripY = origin.Y + Px(328, scale);
                int width = Math.Min(Px(300, scale), Math.Min(frame.Right, desktop.Right) - stripX);
                if (width < Px(40, scale) || !desktop.Contains(new Point(stripX, stripY)))
                    return false;

                using (var strip = new Bitmap(width, 1))
                {
                    using (var graphics = Graphics.FromImage(strip))
                        graphics.CopyFromScreen(stripX, stripY, 0, 0, strip.Size);

                    background = strip.GetPixel(0, 0);
                    if (Math.Abs(background.R - background.B) > 12 || Math.Abs(background.R - background.G) > 12)
                        return false;

                    int edge = 0;
                    while (edge < width && Difference(strip.GetPixel(edge, 0), background) < 6)
                        edge++;

                    if (edge < Px(24, scale) || edge == width)
                        return false;

                bounds = Rectangle.FromLTRB(left, origin.Y + Px(80, scale), stripX + edge,
                    origin.Y + Px(320, scale));
                    return true;
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // The screen may have become unavailable while switching desktops or monitors.
                return false;
            }
        }

        internal static bool HasPageMarkers(Bitmap sample, double scale)
        {
            return HasDiscoverCompass(sample, scale)
                && ColoredPixels(sample, scale, 78, 192, 95, 209,
                       c => c.R >= 170 && c.R - c.G > 55 && c.R - c.B > 55)
                && ColoredPixels(sample, scale, 78, 287, 95, 305,
                       c => c.B >= 160 && c.B - c.R > 46 && c.B - c.G > 42);
        }

        private static bool HasDiscoverCompass(Bitmap sample, double scale)
        {
            return ColoredPixels(sample, scale, 23, 248, 38, 263,
                c => c.G >= 122 && c.G - c.R > 65 && c.G - c.B > 28);
        }

        private static bool ColoredPixels(Bitmap sample, double scale, int left, int top, int right, int bottom,
            Predicate<Color> match)
        {
            int count = 0;
            for (int y = top; y < bottom; y += 2)
            {
                for (int x = left; x < right; x += 2)
                {
                    var color = sample.GetPixel(Px(x - IconArea.X, scale), Px(y - IconArea.Y, scale));
                    if (match(color) && ++count >= 5)
                        return true;
                }
            }
            return false;
        }

        private static int Px(int logical, double scale)
        {
            return (int)Math.Round(logical * scale);
        }

        private static int Difference(Color a, Color b)
        {
            return Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));
        }
    }
}
