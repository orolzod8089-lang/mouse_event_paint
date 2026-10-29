using System.Drawing;

namespace mouse_event_paint
{
    public class CircleShape : Shape
    {
        public CircleShape(
            Color color,
            float width,
            Point start,
            Point end
        ) : base(color, width, start, end)
        {
        }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(Color, Width))
            {
                int x = System.Math.Min(Start.X, End.X);
                int y = System.Math.Min(Start.Y, End.Y);

                int width = System.Math.Abs(End.X - Start.X);
                int height = System.Math.Abs(End.Y - Start.Y);

                g.DrawEllipse(pen, x, y, width, height);
            }
        }

        public void Fill(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color))
            {
                int x = System.Math.Min(Start.X, End.X);
                int y = System.Math.Min(Start.Y, End.Y);

                int width = System.Math.Abs(End.X - Start.X);
                int height = System.Math.Abs(End.Y - Start.Y);

                g.FillEllipse(brush, x, y, width, height);
            }
        }
    }
}