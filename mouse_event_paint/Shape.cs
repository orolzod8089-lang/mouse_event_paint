using System.Drawing;

namespace mouse_event_paint
{
    public abstract class Shape
    {
        public Color Color;
        public float Width;
        public Point Start;
        public Point End;

        public Shape(Color color, float width, Point start, Point end)
        {
            Color = color;
            Width = width;
            Start = start;
            End = end;
        }

        public abstract void Draw(Graphics g);
    }
}