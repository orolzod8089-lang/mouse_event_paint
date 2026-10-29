using System;
using System.Drawing;

namespace mouse_event_paint
{
    public class PieShape : Shape
    {
        public float StartAngle { get; set; }
        public float SweepAngle { get; set; }

        public PieShape(
            Color color,
            float width,
            Point start,
            Point end,
            float startAngle,
            float sweepAngle
        ) : base(color, width, start, end)
        {
            StartAngle = startAngle;
            SweepAngle = sweepAngle;
        }

        public override void Draw(Graphics g)
        {
            int x = Math.Min(Start.X, End.X);
            int y = Math.Min(Start.Y, End.Y);
            int w = Math.Abs(End.X - Start.X);
            int h = Math.Abs(End.Y - Start.Y);

            if (w == 0 || h == 0)
                return;

            using (Pen pen = new Pen(Color, Width))
            {
                g.DrawPie(
                    pen,
                    x, y, w, h,
                    StartAngle, SweepAngle
                );
            }
        }

        public void Fill(Graphics g)
        {
            int x = Math.Min(Start.X, End.X);
            int y = Math.Min(Start.Y, End.Y);
            int w = Math.Abs(End.X - Start.X);
            int h = Math.Abs(End.Y - Start.Y);

            if (w == 0 || h == 0)
                return;

            using (Brush brush = new SolidBrush(Color))
            {
                g.FillPie(
                    brush,
                    x, y, w, h,
                    StartAngle, SweepAngle
                );
            }
        }
    }
}