using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Single source of truth for the application's palette, typography, spacing and drawing helpers.
    /// Contains no runtime dependencies, so it is safe to use from the Windows Forms Designer.
    /// </summary>
    internal static class AppTheme
    {
        public static readonly Color Navy = Color.FromArgb(0x10, 0x1B, 0x35);
        public static readonly Color NavyLight = Color.FromArgb(0x1B, 0x2A, 0x4C);
        public static readonly Color NavyHover = Color.FromArgb(0x24, 0x36, 0x5E);
        public static readonly Color Cream = Color.FromArgb(0xF7, 0xF3, 0xEA);
        public static readonly Color White = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color Gold = Color.FromArgb(0xD6, 0xA8, 0x4F);
        public static readonly Color GoldDark = Color.FromArgb(0xB8, 0x8A, 0x32);
        public static readonly Color GoldSoft = Color.FromArgb(0xF4, 0xE7, 0xC6);

        public static readonly Color TextPrimary = Color.FromArgb(0x1E, 0x29, 0x3F);
        public static readonly Color TextMuted = Color.FromArgb(0x6B, 0x75, 0x89);
        public static readonly Color Border = Color.FromArgb(0xE6, 0xDF, 0xCF);
        public static readonly Color Success = Color.FromArgb(0x2E, 0x9D, 0x70);
        public static readonly Color Danger = Color.FromArgb(0xD9, 0x53, 0x4F);

        public const int Space = 8;
        public const int CardRadius = 12;
        public const int ButtonRadius = 8;
        public const int ShadowSize = 4;

        public static readonly Font FontTitle = new Font("Segoe UI Semibold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontHeading = new Font("Segoe UI Semibold", 14F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontBody = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontBodyBold = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontSmall = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontStat = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Creates a rounded rectangle path. The caller owns and must dispose the path.</summary>
        public static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0) return path;
            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Draws a soft shadow as stacked low-alpha rounded rectangles behind the given bounds.</summary>
        public static void DrawShadow(Graphics g, Rectangle bounds, int radius, int size)
        {
            for (int i = size; i >= 1; i--)
            {
                Rectangle r = new Rectangle(bounds.X - i + 1, bounds.Y - i + 3, bounds.Width + (i - 1) * 2, bounds.Height + (i - 1) * 2);
                using (GraphicsPath path = CreateRoundedPath(r, radius + i))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(10, 16, 27, 53)))
                    g.FillPath(brush, path);
            }
        }

        public static Color Blend(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }
    }
}
