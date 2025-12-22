using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace sales_buy
{
   public class RoundedTextBox : TextBox
    {
        public int BorderRadius { get; set; } = 10;
        public Color BorderColor { get; set; } = ColorTranslator.FromHtml("#0078D7");
        public int BorderSize { get; set; } = 2;
        private bool isFocused = false;

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            this.BorderStyle = BorderStyle.None;
            this.Padding = new Padding(10, 5, 10, 5);
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            isFocused = true;
            this.Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            isFocused = false;
            this.Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, BorderRadius, BorderRadius, 180, 90);
                path.AddArc(this.Width - BorderRadius - 1, 0, BorderRadius, BorderRadius, 270, 90);
                path.AddArc(this.Width - BorderRadius - 1, this.Height - BorderRadius - 1, BorderRadius, BorderRadius, 0, 90);
                path.AddArc(0, this.Height - BorderRadius - 1, BorderRadius, BorderRadius, 90, 90);
                path.CloseFigure();
                this.Region = new Region(path);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            using (Graphics g = e.Graphics)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(isFocused ? ColorTranslator.FromHtml("#005A9E") : BorderColor, BorderSize))
                {
                    g.DrawPath(pen, GetRoundedRectPath(this.ClientRectangle, BorderRadius));
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
