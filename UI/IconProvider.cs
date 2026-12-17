using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Loads icons embedded in the assembly (logical names "Icons.{name}.png").
    /// Returns null when an icon is missing or cannot be decoded. Returned bitmaps are cached and shared:
    /// callers must not dispose them.
    /// </summary>
    internal static class IconProvider
    {
        private const string ResourcePrefix = "Icons.";
        private static readonly Dictionary<string, Bitmap> cache = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
        private static readonly object sync = new object();

        public static Bitmap Get(string name)
        {
            return Get(name, null);
        }

        public static Bitmap Get(string name, Color? tint)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            string key = tint.HasValue ? name + "|" + tint.Value.ToArgb() : name;
            lock (sync)
            {
                Bitmap cached;
                if (cache.TryGetValue(key, out cached)) return cached;
                Bitmap icon = Load(name, tint);
                if (icon != null) cache[key] = icon;
                return icon;
            }
        }

        public static void ClearCache()
        {
            lock (sync)
            {
                foreach (Bitmap bitmap in cache.Values) bitmap.Dispose();
                cache.Clear();
            }
        }

        private static Bitmap Load(string name, Color? tint)
        {
            try
            {
                using (System.IO.Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourcePrefix + name + ".png"))
                {
                    if (stream == null) return null;
                    using (Bitmap source = new Bitmap(stream))
                    {
                        Bitmap result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
                        using (Graphics g = Graphics.FromImage(result))
                        {
                            if (tint.HasValue)
                            {
                                Color c = tint.Value;
                                ColorMatrix matrix = new ColorMatrix(new[]
                                {
                                    new float[] { 0, 0, 0, 0, 0 },
                                    new float[] { 0, 0, 0, 0, 0 },
                                    new float[] { 0, 0, 0, 0, 0 },
                                    new float[] { 0, 0, 0, c.A / 255f, 0 },
                                    new float[] { c.R / 255f, c.G / 255f, c.B / 255f, 0, 1 }
                                });
                                using (ImageAttributes attributes = new ImageAttributes())
                                {
                                    attributes.SetColorMatrix(matrix);
                                    g.DrawImage(source, new Rectangle(0, 0, result.Width, result.Height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
                                }
                            }
                            else
                            {
                                g.DrawImage(source, 0, 0, source.Width, source.Height);
                            }
                        }
                        return result;
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
