using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace BankApplication
{
    public static class UiHelper
    {
        public static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diametr = radius * 2;
            int selectMin = Math.Min(rect.Height, rect.Width);

            if (diametr >= selectMin) diametr = selectMin;

            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, diametr, diametr, 180, 90);
            path.AddArc(rect.Right - diametr, rect.Y, diametr, diametr, 270, 90);
            path.AddArc(rect.Right - diametr, rect.Bottom - diametr, diametr, diametr, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diametr, diametr, diametr, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    public class CustomFlatButton : Button
    {
        private int radius;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius
        {
            get => radius;
            set
            {
                radius = value;
                Invalidate();
            }
        }

        public CustomFlatButton()
        {
            DoubleBuffered = true;

            Radius = 20;
            Width = 100;
            Height = 100;

            SetStyle(ControlStyles.UserPaint |
             ControlStyles.AllPaintingInWmPaint |
             ControlStyles.OptimizedDoubleBuffer |
             ControlStyles.ResizeRedraw |
             ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
        }

        // Дописать метод GetParentBackgroundColor для различных BG
        // Дописать класс CustomPanel
        // Вынести для них нужные свойства для гибкой настройкив самой форме

        protected override void OnPaint(PaintEventArgs pevent)
        {
            try
            {
                var g = pevent.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color parentBg = Parent?.BackColor ?? Color.Transparent;

                var rect = new Rectangle(0, 0, Width - 1, Height - 1);                

                using var path = UiHelper.RoundedPath(rect, Radius);

                var colorBrushBg = Color.Transparent;

                if (Parent is ReaLTaiizor.Controls.CyberGroupBox box)
                {
                    colorBrushBg = box.ColorBackground;
                }

                using var bgBrush = new SolidBrush(colorBrushBg);
                using var bgPen = new Pen(colorBrushBg);

                using var brush = new SolidBrush(Color.Red);
                using var pen = new Pen(Color.Red);

                g.FillRectangle(bgBrush, ClientRectangle);
                g.DrawRectangle(bgPen, ClientRectangle);

                g.FillPath(brush, path);
                g.DrawPath(pen, path);

                TextRectangleDraw(g);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}", $"Ошибка в кнопке {nameof(CustomFlatButton)}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }            
        }

        //private Color GetParentBackgroundColor()
        //{
        //    if (Parent == null) return Color.Transparent;

        //}

        private void TextRectangleDraw(Graphics g)
        {
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;

            if (TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.BottomLeft)
                flags |= TextFormatFlags.Left;
            else if (TextAlign == ContentAlignment.TopRight || TextAlign == ContentAlignment.MiddleRight || TextAlign == ContentAlignment.BottomRight)
                flags |= TextFormatFlags.Right;
            else
                flags |= TextFormatFlags.HorizontalCenter;

            if (TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.TopCenter || TextAlign == ContentAlignment.TopRight)
                flags |= TextFormatFlags.Top;
            else if (TextAlign == ContentAlignment.BottomLeft || TextAlign == ContentAlignment.BottomCenter || TextAlign == ContentAlignment.BottomRight)
                flags |= TextFormatFlags.Bottom;
            else
                flags |= TextFormatFlags.VerticalCenter;

            var textRect = new Rectangle(
                Padding.Left,
                Padding.Top,
                Math.Max(0, Width - Padding.Horizontal),
                Math.Max(0, Height - Padding.Vertical)
            );

            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor, flags);
        }
    }

    public class CustomPanel : Panel
    {
        private int radius;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius
        {
            get => radius;
            set
            {
                radius = value;
                Invalidate();
            }
        }

        public CustomPanel()
        {
            Radius = 20;
            Width = 100;
            Height = 100;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true
                );

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using var path = UiHelper.RoundedPath(rect, Radius);


            using var brush = new SolidBrush(Color.Red);
            using var pen = new Pen(Color.Red);

            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }
    }
}
