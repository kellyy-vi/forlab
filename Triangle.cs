using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.Json.Serialization;

namespace VectorEditor.Tests
{
    /// <summary>
    /// Прямоугольный треугольник
    /// </summary>
    public class Triangle : Figure
    {
        public Triangle() : base() { }

        public Triangle(Rectangle bounds) : base(bounds) { }

        [JsonPropertyName("figureType")]
        public string FigureType => "Triangle";

        public override void Draw(Graphics g)
        {
            var state = g.Save();

            // Применяем поворот
            if (_rotation != 0)
            {
                var center = new PointF(_bounds.X + _bounds.Width / 2f, _bounds.Y + _bounds.Height / 2f);
                g.TranslateTransform(center.X, center.Y);
                g.RotateTransform(_rotation);
                g.TranslateTransform(-center.X, -center.Y);
            }

            var points = new Point[]
            {
                new Point(_bounds.Left, _bounds.Bottom),
                new Point(_bounds.Right, _bounds.Bottom),
                new Point(_bounds.Left, _bounds.Top)
            };
            Point[] InnerPoints = new Point[]
            {
                new Point(points[0].X + _bounds.Width/6, points[0].Y - _bounds.Height/6),
                new Point(points[1].X - _bounds.Width/3, points[1].Y - _bounds.Height/6),
                new Point(points[2].X + _bounds.Width/6, points[2].Y + _bounds.Height/3)
            };

            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            path.AddPolygon(InnerPoints);

            g.FillPath(Brushes.White, path);

            // Заливка градиентом
            var gradientFill = GradientFill;
            if (gradientFill != null)
            {
                g.FillPath(gradientFill, path);
                gradientFill.Dispose();
            }

            // Контур
            using (var pen = new Pen(_stroke.Color, _stroke.Width))
            {
                _stroke.UpdatePen(pen);
                g.DrawPolygon(pen, points);
            }
            using (var pen = new Pen(_stroke.Color, _stroke.Width))
            {
                _stroke.UpdatePen(pen);
                g.DrawPolygon(pen, InnerPoints);
            }

            g.Restore(state);
        }

        public override bool HitTest(Point point)
        {
            // Проверка попадания в треугольник
            var p1 = new Point(_bounds.Left, _bounds.Bottom);
            var p2 = new Point(_bounds.Right, _bounds.Bottom);
            var p3 = new Point(_bounds.Left, _bounds.Top);

            return IsPointInTriangle(point, p1, p2, p3);
        }

        private bool IsPointInTriangle(Point p, Point a, Point b, Point c)
        {
            var denom = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y);
            if (Math.Abs(denom) < 0.001) return false;

            var alpha = ((b.Y - c.Y) * (p.X - c.X) + (c.X - b.X) * (p.Y - c.Y)) / (float)denom;
            var beta = ((c.Y - a.Y) * (p.X - c.X) + (a.X - c.X) * (p.Y - c.Y)) / (float)denom;
            var gamma = 1 - alpha - beta;

            return alpha >= 0 && beta >= 0 && gamma >= 0;
        }

        public override Figure Clone()
        {
            var clone = new Triangle(new Rectangle(_bounds.X + 10, _bounds.Y + 10, _bounds.Width, _bounds.Height));
            clone._stroke = new Stroke
            {
                ColorArgb = _stroke.ColorArgb,
                Width = _stroke.Width,
                DashStyleValue = _stroke.DashStyleValue,
                Alpha = _stroke.Alpha
            };
            clone._rotation = _rotation;
            clone._hasGradient = _hasGradient;
            clone._gradientStartColorArgb = _gradientStartColorArgb;
            clone._gradientEndColorArgb = _gradientEndColorArgb;
            return clone;
        }
    }
}