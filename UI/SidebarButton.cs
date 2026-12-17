using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>Navigation button for the navy sidebar, with icon, hover state and a gold active indicator.</summary>
    [DesignerCategory("Code")]
    public class SidebarButton : Button
    {
        private bool active;
        private bool hovered;
        private string iconName = string.Empty;
        private bool indent;
        private bool expandable;
        private bool expanded;

        public SidebarButton()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = AppTheme.FontBody;
            Cursor = Cursors.Hand;
            Size = new Size(220, 46);
            TextAlign = ContentAlignment.MiddleLeft;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Active { get { return active; } set { active = value; Invalidate(); } }

        /// <summary>Name of an embedded icon (see IconProvider), for example "dashboard".</summary>
        [Category("Appearance"), DefaultValue("")]
        public string IconName { get { return iconName; } set { iconName = value ?? string.Empty; Invalidate(); } }

        /// <summary>Draws the button as an indented sub-item of an expandable group.</summary>
        [Category("Appearance"), DefaultValue(false)]
        public bool Indent { get { return indent; } set { indent = value; Invalidate(); } }

        /// <summary>Shows a chevron for a group header.</summary>
        [Category("Appearance"), DefaultValue(false)]
        public bool Expandable { get { return expandable; } set { expandable = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(false)]
        public bool Expanded { get { return expanded; } set { expanded = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color surface = Parent != null ? Parent.BackColor : AppTheme.Navy;
            using (SolidBrush back = new SolidBrush(surface))
                e.Graphics.FillRectangle(back, ClientRectangle);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(AppTheme.Space, 2, Width - AppTheme.Space * 2, Height - 5);
            if (active || hovered)
            {
                using (GraphicsPath path = AppTheme.CreateRoundedPath(bounds, AppTheme.ButtonRadius))
                using (SolidBrush brush = new SolidBrush(active ? AppTheme.NavyLight : AppTheme.NavyHover))
                    e.Graphics.FillPath(brush, path);
            }
            if (active)
            {
                using (GraphicsPath bar = AppTheme.CreateRoundedPath(new Rectangle(bounds.Left, bounds.Top + 8, 4, bounds.Height - 16), 2))
                using (SolidBrush gold = new SolidBrush(AppTheme.Gold))
                    e.Graphics.FillPath(gold, bar);
            }

            Color foreground = active ? AppTheme.Gold : Color.FromArgb(220, 226, 238);
            int iconSize = 20;
            int shift = indent ? 28 : 0;
            int textLeft = bounds.Left + 20 + shift;
            Bitmap icon = indent ? null : IconProvider.Get(iconName, foreground);
            if (icon != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(icon, new Rectangle(bounds.Left + 16, (Height - iconSize) / 2, iconSize, iconSize));
                textLeft = bounds.Left + 16 + iconSize + 12;
            }
            Font font = active ? AppTheme.FontBodyBold : (indent ? AppTheme.FontSmall : AppTheme.FontBody);
            int textRight = bounds.Right - (expandable ? 28 : 0);
            Rectangle textRect = new Rectangle(textLeft, 0, Math.Max(1, textRight - textLeft - AppTheme.Space), Height);
            if (expandable)
            {
                int cx = bounds.Right - 20, cy = Height / 2;
                Point[] chevron = expanded
                    ? new[] { new Point(cx - 4, cy - 2), new Point(cx, cy + 2), new Point(cx + 4, cy - 2) }
                    : new[] { new Point(cx - 2, cy - 4), new Point(cx + 2, cy), new Point(cx - 2, cy + 4) };
                using (Pen pen = new Pen(foreground, 2F))
                    e.Graphics.DrawLines(pen, chevron);
            }
            TextRenderer.DrawText(e.Graphics, Text, font, textRect, foreground, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }
}
