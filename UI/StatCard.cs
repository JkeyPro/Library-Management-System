using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Dashboard statistic card: icon badge, large value and caption. Fully self-painted, so it
    /// creates no child controls and serializes cleanly in the Designer.
    /// </summary>
    [DesignerCategory("Code")]
    public class StatCard : CardPanel
    {
        private string value = "—";
        private string caption = "Caption";
        private string iconName = string.Empty;
        private Color accentColor = AppTheme.Gold;

        public StatCard()
        {
            Size = new Size(240, 104);
        }

        [Category("Appearance"), DefaultValue("—")]
        public string Value { get { return value; } set { this.value = value ?? string.Empty; Invalidate(); } }

        [Category("Appearance"), DefaultValue("Caption")]
        public string Caption { get { return caption; } set { caption = value ?? string.Empty; Invalidate(); } }

        /// <summary>Name of an embedded icon (see IconProvider), for example "books".</summary>
        [Category("Appearance"), DefaultValue("")]
        public string IconName { get { return iconName; } set { iconName = value ?? string.Empty; Invalidate(); } }

        [Category("Appearance"), DefaultValue(typeof(Color), "214, 168, 79")]
        public Color AccentColor { get { return accentColor; } set { accentColor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle card = CardBounds;
            int pad = AppTheme.Space * 2;
            int badge = 48;
            Rectangle badgeRect = new Rectangle(card.Left + pad, card.Top + (card.Height - badge) / 2, badge, badge);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = AppTheme.CreateRoundedPath(badgeRect, 12))
            using (SolidBrush brush = new SolidBrush(AppTheme.Blend(AppTheme.White, accentColor, 0.18f)))
                e.Graphics.FillPath(brush, path);

            Bitmap icon = IconProvider.Get(iconName, AppTheme.GoldDark);
            if (icon != null)
            {
                int size = 24;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(icon, new Rectangle(badgeRect.Left + (badge - size) / 2, badgeRect.Top + (badge - size) / 2, size, size));
            }

            int textLeft = badgeRect.Right + AppTheme.Space * 2;
            int textWidth = Math.Max(1, card.Right - textLeft - pad);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Size valueSize = TextRenderer.MeasureText(e.Graphics, "0", AppTheme.FontStat, new Size(int.MaxValue, int.MaxValue), flags);
            Size captionSize = TextRenderer.MeasureText(e.Graphics, "0", AppTheme.FontSmall, new Size(int.MaxValue, int.MaxValue), flags);
            int total = valueSize.Height + captionSize.Height + 2;
            int top = card.Top + (card.Height - total) / 2;
            TextRenderer.DrawText(e.Graphics, value, AppTheme.FontStat, new Rectangle(textLeft, top, textWidth, valueSize.Height), AppTheme.Navy, flags);
            TextRenderer.DrawText(e.Graphics, caption, AppTheme.FontSmall, new Rectangle(textLeft, top + valueSize.Height + 2, textWidth, captionSize.Height), AppTheme.TextMuted, flags);
        }
    }
}
