using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public enum ThemedButtonStyle
    {
        Primary,
        Secondary,
        Danger
    }

    /// <summary>Rounded, self-painted button with Primary (gold), Secondary and Danger variants.</summary>
    [DesignerCategory("Code")]
    public class ThemedButton : Button
    {
        private ThemedButtonStyle buttonStyle = ThemedButtonStyle.Primary;
        private int cornerRadius = AppTheme.ButtonRadius;
        private string iconName = string.Empty;
        private bool hovered;
        private bool pressed;

        public ThemedButton()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = AppTheme.FontBodyBold;
            Cursor = Cursors.Hand;
            Size = new Size(120, 40);
        }

        [Category("Appearance"), DefaultValue(ThemedButtonStyle.Primary)]
        public ThemedButtonStyle ButtonStyle { get { return buttonStyle; } set { buttonStyle = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(AppTheme.ButtonRadius)]
        public int CornerRadius { get { return cornerRadius; } set { cornerRadius = Math.Max(0, value); Invalidate(); } }

        /// <summary>Name of an embedded icon (see IconProvider). Empty for none.</summary>
        [Category("Appearance"), DefaultValue("")]
        public string IconName { get { return iconName; } set { iconName = value ?? string.Empty; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            CardPanel card = Parent as CardPanel;
            Color surface = card != null ? card.CardColor : (Parent != null ? Parent.BackColor : AppTheme.Cream);
            using (SolidBrush back = new SolidBrush(surface))
                e.Graphics.FillRectangle(back, ClientRectangle);

            Color fill, border, text;
            switch (buttonStyle)
            {
                case ThemedButtonStyle.Secondary:
                    fill = AppTheme.White; border = AppTheme.Border; text = AppTheme.TextPrimary;
                    if (hovered) fill = AppTheme.GoldSoft;
                    break;
                case ThemedButtonStyle.Danger:
                    fill = AppTheme.Danger; border = AppTheme.Danger; text = AppTheme.White;
                    if (hovered) fill = AppTheme.Blend(fill, AppTheme.Navy, 0.12f);
                    break;
                default:
                    fill = AppTheme.Gold; border = AppTheme.Gold; text = AppTheme.Navy;
                    if (hovered) fill = AppTheme.GoldDark;
                    break;
            }
            if (pressed) fill = AppTheme.Blend(fill, AppTheme.Navy, 0.15f);
            if (!Enabled)
            {
                fill = AppTheme.Blend(fill, AppTheme.White, 0.6f);
                border = AppTheme.Border;
                text = AppTheme.TextMuted;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = AppTheme.CreateRoundedPath(bounds, cornerRadius))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            Bitmap icon = IconProvider.Get(iconName, text);
            int iconSize = 18;
            Rectangle textRect = ClientRectangle;
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (icon != null && !string.IsNullOrEmpty(Text))
            {
                Size textSize = TextRenderer.MeasureText(e.Graphics, Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                int gap = AppTheme.Space;
                int total = iconSize + gap + textSize.Width;
                int left = Math.Max(AppTheme.Space, (Width - total) / 2);
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(icon, new Rectangle(left, (Height - iconSize) / 2, iconSize, iconSize));
                textRect = new Rectangle(left + iconSize + gap, 0, Math.Max(1, Width - left - iconSize - gap - AppTheme.Space), Height);
                flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            }
            else if (icon != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(icon, new Rectangle((Width - iconSize) / 2, (Height - iconSize) / 2, iconSize, iconSize));
                return;
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, text, flags);
        }
    }
}
