using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Rounded card with a soft shadow. BackColor is the surrounding surface (shown in the corners);
    /// CardColor is the fill of the card itself. Child controls are laid out inside the card.
    /// </summary>
    [DesignerCategory("Code")]
    public class CardPanel : Panel
    {
        private int cornerRadius = AppTheme.CardRadius;
        private int shadowSize = AppTheme.ShadowSize;
        private bool showShadow = true;
        private Color cardColor = AppTheme.White;
        private Color borderColor = AppTheme.Border;

        public CardPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = AppTheme.Cream;
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "255, 255, 255")]
        public Color CardColor { get { return cardColor; } set { cardColor = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(typeof(Color), "230, 223, 207")]
        public Color BorderColor { get { return borderColor; } set { borderColor = value; Invalidate(); } }

        [Category("Appearance"), DefaultValue(AppTheme.CardRadius)]
        public int CornerRadius { get { return cornerRadius; } set { cornerRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Appearance"), DefaultValue(true)]
        public bool ShowShadow { get { return showShadow; } set { showShadow = value; PerformLayout(); Invalidate(); } }

        [Category("Appearance"), DefaultValue(AppTheme.ShadowSize)]
        public int ShadowSize { get { return shadowSize; } set { shadowSize = Math.Max(0, value); PerformLayout(); Invalidate(); } }

        [Browsable(false)]
        public Rectangle CardBounds
        {
            get
            {
                int inset = showShadow ? shadowSize : 0;
                return new Rectangle(inset, inset, Math.Max(1, Width - inset * 2 - 1), Math.Max(1, Height - inset * 2 - 1));
            }
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                int inset = showShadow ? shadowSize : 0;
                return Rectangle.FromLTRB(r.Left + inset, r.Top + inset, Math.Max(r.Left + inset, r.Right - inset), Math.Max(r.Top + inset, r.Bottom - inset));
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = CardBounds;
            if (showShadow && shadowSize > 0) AppTheme.DrawShadow(e.Graphics, bounds, cornerRadius, shadowSize);
            using (GraphicsPath path = AppTheme.CreateRoundedPath(bounds, cornerRadius))
            using (SolidBrush fill = new SolidBrush(cardColor))
            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
