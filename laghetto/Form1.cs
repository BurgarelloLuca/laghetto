using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace laghetto
{
    public partial class Form1 : Form
    {
        int[,] canvas;
        bool drawing = false;

        const int scale = 5;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            canvas = new int[this.ClientSize.Width, this.ClientSize.Height];
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            drawing = true;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            drawing = false;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing) return;

            DrawPixel(e.X, e.Y, 1);
            Invalidate();
        }

        private void DrawPixel(int x, int y, int value)
        {
            for (int dx = 0; dx < scale; dx++)
            {
                for (int dy = 0; dy < scale; dy++)
                {
                    int px = x + dx;
                    int py = y + dy;

                    if (px >= 0 && px < canvas.GetLength(0) &&
                        py >= 0 && py < canvas.GetLength(1))
                    {
                        canvas[px, py] = value;
                    }
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Draw(e);
        }

        private void Draw(PaintEventArgs e)
        {
            for (int x = 0; x < canvas.GetLength(0); x++)
            {
                for (int y = 0; y < canvas.GetLength(1); y++)
                {
                    if (canvas[x, y] == 1)
                        e.Graphics.FillRectangle(Brushes.Black, x, y, 1, 1);
                    else if (canvas[x, y] == 2)
                        e.Graphics.FillRectangle(Brushes.Blue, x, y, 1, 1);
                }
            }
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            FloodFill(e.X, e.Y);
            Invalidate();
        }

        void FloodFill(int startX, int startY)
        {
            if (startX < 0 || startX >= canvas.GetLength(0) ||
                startY < 0 || startY >= canvas.GetLength(1))
                return;

            int target = canvas[startX, startY];
            if (target != 0) return;

            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));

            while (stack.Count > 0)
            {
                Point p = stack.Pop();
                int x = p.X;
                int y = p.Y;

                if (x < 0 || x >= canvas.GetLength(0) ||
                    y < 0 || y >= canvas.GetLength(1))
                    continue;

                if (canvas[x, y] != target)
                    continue;

                canvas[x, y] = 2;

                stack.Push(new Point(x + 1, y));
                stack.Push(new Point(x - 1, y));
                stack.Push(new Point(x, y + 1));
                stack.Push(new Point(x, y - 1));
            }
        }
    }
}