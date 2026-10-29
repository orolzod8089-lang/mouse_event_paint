using System;
using System.Drawing;

namespace mouse_event_paint
{
    public class RectDraw : Shape
    {
        public RectDraw(Color color, float width, Point start, Point end)
            : base(color, width, start, end)
        {
        }

        public override void Draw(Graphics g)
        {
            int x = Math.Min(Start.X, End.X);
            int y = Math.Min(Start.Y, End.Y);

            int width = Math.Abs(End.X - Start.X);
            int height = Math.Abs(End.Y - Start.Y);

            using (Pen rectPen = new Pen(Color, Width))
            {
                g.DrawRectangle(rectPen, x, y, width, height);
            }
        }
    }
}