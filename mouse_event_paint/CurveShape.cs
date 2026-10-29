using System.Drawing;

namespace mouse_event_paint
{
    public class CurveShape : Shape
    {
        public Point[] Points { get; set; }

        public CurveShape(Color color, float width, Point[] points)
            : base(color, width, points[0], points[points.Length - 1])
        {
            Points = points;
        }

        public override void Draw(Graphics g)
        {
            if (Points.Length >= 2)
            {
                using (Pen pen = new Pen(Color, Width))
                {
                    g.DrawCurve(pen, Points);
                }
            }
        }
    }
}