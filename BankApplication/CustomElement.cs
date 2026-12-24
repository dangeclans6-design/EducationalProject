using ReaLTaiizor.Enum.Metro;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using static ReaLTaiizor.Drawing.Poison.PoisonPaint;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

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

        public static Color GetParentBackgroundColor(Control ctr)
        {
            if (ctr.Parent is ReaLTaiizor.Forms.MetroForm metroForm) return metroForm.BackgroundColor;

            if (ctr.Parent is CustomPanel cp) return cp.MainColor;

            return Color.FromArgb(30, 30, 30);

            // ЕСЛИ НЕОБХОДИМО ТО ТУТ ДАЛЬШЕ ДОПИСЫВАТЬ PARENT!!!
        }

        public static int Lerp(int start, int end, float speedAnim)
        {
            return (int)(start + (end - start) * speedAnim);
        }
    }

    public class CustomFlatButton : Button
    {
        private int radius = 5;
        private bool isHover = false;
        private bool isPressed = false;

        private Color hoverColor = Color.FromArgb(65, 65, 70);
        private Color colorPressed = Color.FromArgb(100, 100, 100);
        private Color mainColor = Color.FromArgb(50, 30, 50);
        private Color penColor = Color.FromArgb(50, 50, 50);

        private Color mainForeColor;
        private Color foreColorIsHover = Color.White;
        private Color foreColorIsPressed = Color.White;

        private Color currentColor;
        private Color targetColor;
        private readonly Timer hoverTimer = new();
        private int intervalTimer = 15;
        private float animationSpeed = 0.5f;


        [Category("Внешний вид")]
        [Description("Радиус скругления")]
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

        [Category("Внешний вид")]
        [Description("Цвет панели (цвет заливки самой панели)")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color MainColor
        {
            get => mainColor;
            set
            {
                if (mainColor == value) return;

                mainColor = value;
                currentColor = value;
                targetColor = value;

                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет обводки")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PenColor
        {
            get => penColor;
            set
            {
                if (penColor == value) return;
                penColor = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет кнопки при наведении на неё")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HoverColor
        {
            get => hoverColor;
            set
            {
                if (hoverColor == value) return;
                hoverColor = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет кнопки при нажатии на неё")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ColorPressed
        {
            get => colorPressed;
            set
            {
                if (colorPressed == value) return;
                colorPressed = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет текста при наведении на кнопку")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ForeColorIsHover
        {
            get => foreColorIsHover;
            set
            {
                if (foreColorIsHover == value) return;
                foreColorIsHover = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет текста при нажатии на кнопку")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ForeColorIsPressed
        {
            get => foreColorIsPressed;
            set
            {
                if (foreColorIsPressed == value) return;
                foreColorIsPressed = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Интервал таймера (от 10 до 30 мс.)")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int IntervalTimer
        {
            get => intervalTimer;
            set
            {
                if (value < 10 || value > 30) return;
                intervalTimer = value;
                hoverTimer.Interval = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Скорость анимации (от 0.05 до 0.5)")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float AnimationSpeed
        {
            get => animationSpeed;
            set
            {
                if (animationSpeed < 0.05f || animationSpeed > 0.5f) return;
                animationSpeed = value;
                Invalidate();
            }
        }

        public CustomFlatButton()
        {
            Width = 100;
            Height = 50;
            ForeColor = Color.White;

            SetStyle(ControlStyles.UserPaint |
             ControlStyles.AllPaintingInWmPaint |
             ControlStyles.OptimizedDoubleBuffer |
             ControlStyles.ResizeRedraw |
             ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;

            currentColor = MainColor;
            targetColor = MainColor;
            hoverTimer.Interval = IntervalTimer;
            hoverTimer.Tick += OnAnimationTick;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            try
            {
                var g = pevent.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new Rectangle(0, 0, Width - 1, Height - 1);

                using var path = UiHelper.RoundedPath(rect, Radius);

                var colorBrushBg = UiHelper.GetParentBackgroundColor(this);

                using var bgBrush = new SolidBrush(colorBrushBg);
                using var bgPen = new Pen(colorBrushBg);

                using var brush = new SolidBrush(currentColor);
                using var pen = new Pen(PenColor);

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

        private void OnAnimationTick(object sender, EventArgs e)
        {
            int r = UiHelper.Lerp(currentColor.R, targetColor.R, AnimationSpeed);
            int g = UiHelper.Lerp(currentColor.G, targetColor.G, AnimationSpeed);
            int b = UiHelper.Lerp(currentColor.B, targetColor.B, AnimationSpeed);

            currentColor = Color.FromArgb(r, g, b);

            if (Math.Abs(targetColor.R - r) <= 1 && Math.Abs(targetColor.G - g) <= 1 && Math.Abs(targetColor.B - b) <= 1)
            {
                currentColor = targetColor;
                hoverTimer.Stop();
            }

            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            isHover = true;

            mainForeColor = ForeColor;
            ForeColor = ForeColorIsHover;

            targetColor = HoverColor;
            hoverTimer.Start();

            Invalidate();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            isHover = false;
            isPressed = false;

            ForeColor = mainForeColor;

            targetColor = MainColor;
            hoverTimer.Start();

            Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);

            if (mevent.Button == MouseButtons.Left)
            {
                isPressed = true;

                ForeColor = ForeColorIsPressed;

                targetColor = ColorPressed;
                hoverTimer.Start();

                Invalidate();
            }
        }
        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);

            isPressed = false;

            ForeColor = isHover ? ForeColorIsHover : mainForeColor;
            targetColor = isHover ? HoverColor : MainColor;

            hoverTimer.Start();

            Invalidate();
        }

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
        private int radius = 5;
        private Color mainColor = Color.FromArgb(50, 50, 50);
        private Color penColor = Color.FromArgb(50, 50, 50);
        

        [Category("Внешний вид")]
        [Description("Радиус скругления")]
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

        [Category("Внешний вид")]
        [Description("Цвет панели (цвет заливки самой панели)")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color MainColor
        {
            get => mainColor;
            set
            {
                if (mainColor == value) return;
                mainColor = value;
                Invalidate();
            }
        }

        [Category("Внешний вид")]
        [Description("Цвет обводки")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PenColor
        {
            get => penColor;
            set
            {
                if (penColor == value) return;
                penColor = value;
                Invalidate();
            }
        }

        public CustomPanel()
        {
            Width = 100;
            Height = 50;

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


            using var brush = new SolidBrush(MainColor);
            using var pen = new Pen(PenColor);

            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }
    }
}
