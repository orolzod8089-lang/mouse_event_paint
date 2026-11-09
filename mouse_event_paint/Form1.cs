using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace mouse_event_paint
{
    public partial class Form1 : Form
    {
        // Зурсан дүрсүүдийг хадгалах
        private List<Shape> shapes = new List<Shape>();

        // Үзэгний тохиргоо
        private Color penColor = Color.Black;
        private float penWidth = 2;

        // Зурах горимууд
        private bool draw = false;
        private bool drawRectangle = false;
        private bool drawCircle = false;
        private bool drawPie = false;
        private bool drawPolygon = false;
        private bool drawCurve = false;
        private List<Point> curvePoints = new List<Point>();

        // Олон өнцөгтийн цэгүүдийг хадгалах
        private List<Point> polygonPoints = new List<Point>();

        // Хулганы цэгүүд
        private Point startPoint;
        private Point currentPoint;

        // Үзэгний өргөн сонгох
        private ToolStripComboBox toolStripComboBox1;

        public Form1()
        {
            InitializeComponent();

            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;

            this.DoubleBuffered = true;

            // Үзэгний өргөний жагсаалт
            toolStripComboBox1 = new ToolStripComboBox();

            for (int i = 1; i <= 10; i++)
            {
                toolStripComboBox1.Items.Add(i);
            }

            toolStripComboBox1.DropDownStyle =
                ComboBoxStyle.DropDownList;

            toolStripComboBox1.SelectedIndex = 1;

            toolStripComboBox1.SelectedIndexChanged +=
                toolStripComboBox1_SelectedIndexChanged;

            menuStrip1.Items.Add(toolStripComboBox1);

            penWidth = Convert.ToSingle(
                toolStripComboBox1.SelectedItem
            );

            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
        }

        // Form ачаалагдах
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Үзэгний өргөн сонгох
        private void toolStripComboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (toolStripComboBox1.SelectedItem != null)
            {
                penWidth = Convert.ToSingle(
                    toolStripComboBox1.SelectedItem
                );
            }
        }

        // Өнгө сонгох
        private void colorToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = penColor;

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    penColor = colorDialog.Color;
                }
            }
        }

        // Бүх дүрсийг арилгах
        private void clearToolStripMenuItem_Click(
    object sender, EventArgs e)
        {
            shapes.Clear();
            polygonPoints.Clear();

            draw = false;
            drawPolygon = false;
            lineStarted = false;

            this.Invalidate();
        }

        // Програм хаах
        private void closeToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        // Шулуун зурах горим
        private void lineToolStripMenuItem_Click(
     object sender, EventArgs e)
        {
            drawRectangle = false;
            drawCircle = false;
            drawPie = false;
            drawPolygon = false;

            polygonPoints.Clear();

            draw = false;
            lineStarted = false;

            this.Invalidate();
        }

        // Тэгш өнцөгт зурах горим
        private void rectangleToolStripMenuItem_Click(
     object sender, EventArgs e)
        {
            drawRectangle = true;
            drawCircle = false;
            drawPie = false;
            drawPolygon = false;

            polygonPoints.Clear();

            draw = false;
            lineStarted = false;

            this.Invalidate();
        }

        // Дугуй зурах горим
        private void circleToolStripMenuItem_Click(
    object sender, EventArgs e)
        {
            drawRectangle = false;
            drawCircle = true;
            drawPie = false;
            drawPolygon = false;

            polygonPoints.Clear();

            draw = false;
            lineStarted = false;

            this.Invalidate();
        }

        // Pie буюу дугуйн зүсэм зурах горим
        private void pieToolStripMenuItem_Click(
      object sender, EventArgs e)
        {
            drawRectangle = false;
            drawCircle = false;
            drawPie = true;
            drawPolygon = false;

            polygonPoints.Clear();

            draw = false;
            lineStarted = false;

            this.Invalidate();
        }
        private void curveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            drawRectangle = false;
            drawCircle = false;
            drawPie = false;
            drawPolygon = false;
            drawCurve = true;

            draw = false;
            lineStarted = false;

            polygonPoints.Clear();
            curvePoints.Clear();

            this.Invalidate();
        }

        // Хулгана дарах
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            // Curve зурах эхлэл
            if (drawCurve)
            {
                if (e.Button == MouseButtons.Left)
                {
                    curvePoints.Clear();
                    curvePoints.Add(e.Location);
                    draw = true;
                }

                return;
            }
            if (e.Button != MouseButtons.Left &&
                e.Button != MouseButtons.Right)
                return;
            
            // Polygon зурах
            if (drawPolygon)
            {
                // Баруун товч дарвал Polygon-ийг дуусгана
                if (e.Button == MouseButtons.Right)
                {
                    if (polygonPoints.Count >= 3)
                    {
                        Shape polygon = new PolygonShape(
                            penColor,
                            penWidth,
                            polygonPoints.ToArray()
                        );

                        shapes.Add(polygon);
                    }

                    polygonPoints.Clear();

                    // Polygon зурах горимыг унтраана
                    drawPolygon = false;

                    this.Invalidate();
                    return;
                }

                // Зүүн товчоор цэг нэмнэ
                polygonPoints.Add(e.Location);
                currentPoint = e.Location;
                this.Invalidate();

                return;
            }

            // Rectangle, Circle, Pie зурах
            if (drawRectangle || drawCircle || drawPie)
            {
                startPoint = e.Location;
                currentPoint = e.Location;
                draw = true;
                return;
            }

            // Line зурах
            if (!lineStarted)
            {
                lineStartPoint = e.Location;
                lineStarted = true;
            }
            else
            {
                Shape line = new LineDraw(
                    penColor,
                    penWidth,
                    lineStartPoint,
                    e.Location
                );

                shapes.Add(line);

                lineStarted = false;
                this.Invalidate();
            }
        }

        private bool lineStarted = false;
        private Point lineStartPoint;

       
        // Хулгана хөдөлгөх
private void Form1_MouseMove(
    object sender, MouseEventArgs e)
        {
            // Curve зурах
            if (drawCurve && draw &&
                e.Button == MouseButtons.Left)
            {
                curvePoints.Add(e.Location);
                this.Invalidate();
                return;
            }
            // Polygon-ийн урьдчилсан дүрслэл
            if (drawPolygon && polygonPoints.Count > 0)
            {
                currentPoint = e.Location;
                this.Invalidate();
                return;
            }

            // Rectangle, Circle, Pie-ийн урьдчилсан дүрслэл
            if (draw &&
                (drawRectangle || drawCircle || drawPie))
            {
                currentPoint = e.Location;
                this.Invalidate();
            }
        }
        

        // Хулганын товч суллах
        private void Form1_MouseUp(
            object sender, MouseEventArgs e)
        {
            // Curve зурахыг дуусгах
            if (drawCurve && draw)
            {
                if (curvePoints.Count >= 2)
                {
                    Shape curve = new CurveShape(
                        penColor,
                        penWidth,
                        curvePoints.ToArray()
                    );

                    shapes.Add(curve);
                }

                curvePoints.Clear();
                draw = false;

                this.Invalidate();
                return;
            }
            if (!draw ||
                (!drawRectangle && !drawCircle && !drawPie))
            {
                return;
            }

            currentPoint = e.Location;

            if (startPoint != currentPoint)
            {
                Shape shape;

                if (drawRectangle)
                {
                    shape = new RectDraw(
                        penColor,
                        penWidth,
                        startPoint,
                        currentPoint
                    );
                }
                else if (drawCircle)
                {
                    shape = new CircleShape(
                        penColor,
                        penWidth,
                        startPoint,
                        currentPoint
                    );
                }
                else
                {
                    shape = new PieShape(
                        penColor,
                        penWidth,
                        startPoint,
                        currentPoint,
                        0,
                        90
                    );
                }

                shapes.Add(shape);
            }

            draw = false;
            this.Invalidate();
        }

        // Дүрсүүдийг дэлгэц дээр зурах
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            // Өмнө зурсан дүрсүүд
            foreach (Shape shape in shapes)
            {
                shape.Draw(e.Graphics);
            }

            // Rectangle, Circle, Pie-ийн урьдчилсан дүрслэл
            if (draw &&
                (drawRectangle || drawCircle || drawPie))
            {
                int x = Math.Min(
                    startPoint.X,
                    currentPoint.X
                );

                int y = Math.Min(
                    startPoint.Y,
                    currentPoint.Y
                );

                int width = Math.Abs(
                    currentPoint.X - startPoint.X
                );

                int height = Math.Abs(
                    currentPoint.Y - startPoint.Y
                );

                using (Pen previewPen =
                    new Pen(penColor, penWidth))
                {
                    if (drawRectangle)
                    {
                        e.Graphics.DrawRectangle(
                            previewPen,
                            x,
                            y,
                            width,
                            height
                        );
                    }
                    else if (drawCircle)
                    {
                        e.Graphics.DrawEllipse(
                            previewPen,
                            x,
                            y,
                            width,
                            height
                        );
                    }
                    else if (drawPie &&
                             width > 0 &&
                             height > 0)
                    {
                        e.Graphics.DrawPie(
                            previewPen,
                            x,
                            y,
                            width,
                            height,
                            0,
                            90
                        );
                    }
                }
            }

            // Polygon-ийн урьдчилсан дүрслэл
            if (drawPolygon && polygonPoints.Count > 0)
            {
                using (Pen polygonPen =
                    new Pen(penColor, penWidth))
                {
                    if (polygonPoints.Count >= 2)
                    {
                        e.Graphics.DrawLines(
                            polygonPen,
                            polygonPoints.ToArray()
                        );
                    }

                    Point lastPoint =
                        polygonPoints[polygonPoints.Count - 1];

                    if (lastPoint != currentPoint)
                    {
                        e.Graphics.DrawLine(
                            polygonPen,
                            lastPoint,
                            currentPoint
                        );
                    }
                }
            }
            //// Curve-ийн урьдчилсан дүрслэл
            if (drawCurve && draw && curvePoints.Count >= 2)
            {
                using (Pen curvePen = new Pen(penColor, penWidth))
                {
                    e.Graphics.DrawCurve(
                        curvePen,
                        curvePoints.ToArray()
                    );
                }
            }
        }
        private void polygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            drawRectangle = false;
            drawCircle = false;
            drawPie = false;
            drawPolygon = true;

            draw = false;
            lineStarted = false;

            polygonPoints.Clear();

            this.Invalidate();
        }
    }
}
