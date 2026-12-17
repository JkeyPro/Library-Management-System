using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>Page title and subtitle strip. Place action buttons on top of it (right-anchored) as needed.</summary>
    [DesignerCategory("Code")]
    public class PageHeader : Control
    {
        private string title = "Page title";
        private string subtitle = string.Empty;

        public PageHeader()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = AppTheme.Cream;
            Dock = DockStyle.Top;
            Height = 80;
        }

        [Category("Appearance"), DefaultValue("Page title")]
        public string Title { get { return title; } set { title = value ?? string.Empty; Invalidate(); } }

        [Category("Appearance"), DefaultValue("")]
        public string Subtitle { get { return subtitle; } set { subtitle = value ?? string.Empty; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            Size titleSize = TextRenderer.MeasureText(e.Graphics, "Ag", AppTheme.FontTitle, new Size(int.MaxValue, int.MaxValue), flags);
            Size subSize = TextRenderer.MeasureText(e.Graphics, "Ag", AppTheme.FontBody, new Size(int.MaxValue, int.MaxValue), flags);
            bool hasSubtitle = subtitle.Length > 0;
            int total = titleSize.Height + (hasSubtitle ? subSize.Height + 2 : 0);
            int top = Math.Max(0, (Height - total) / 2);
            int width = Math.Max(1, Width - Padding.Horizontal);
            TextRenderer.DrawText(e.Graphics, title, AppTheme.FontTitle, new Rectangle(Padding.Left, top, width, titleSize.Height), AppTheme.Navy, flags);
            if (hasSubtitle)
                TextRenderer.DrawText(e.Graphics, subtitle, AppTheme.FontBody, new Rectangle(Padding.Left, top + titleSize.Height + 2, width, subSize.Height), AppTheme.TextMuted, flags);
        }
    }
}
