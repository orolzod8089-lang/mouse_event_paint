using System.Drawing;
using System.Drawing.Drawing2D;

namespace mouse_event_paint
{
    public class LineDraw : Shape
    {
        public LineDraw(Color color, float width, Point start, Point end)
            : base(color, width, start, end)
        {
        }

        public override void Draw(Graphics g)
        {
            using (Pen linePen = new Pen(Color, Width))
            {
                linePen.StartCap = LineCap.Round;
                linePen.EndCap = LineCap.Round;

                g.DrawLine(linePen, Start, End);
            }
        }
    }
}