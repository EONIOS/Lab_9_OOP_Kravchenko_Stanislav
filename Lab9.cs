using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab9_OOP_Kravchenko
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            this.Invalidate(); 
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; 
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; 


            int cx = this.ClientSize.Width / 2;  
            int cy = this.ClientSize.Height / 2; 
            float a = (float)numA.Value;        

            Pen axisPen = new Pen(Color.Gray, 1);
            g.DrawLine(axisPen, 0, cy, this.ClientSize.Width, cy); 
            g.DrawLine(axisPen, cx, 0, cx, this.ClientSize.Height); 
            g.DrawString("X", this.Font, Brushes.Black, this.ClientSize.Width - 20, cy + 5);
            g.DrawString("Y", this.Font, Brushes.Black, cx + 5, 5);

            if (a > 0)
            {
                DrawCardioid(g, cx, cy, a);
            }
        }

        private void DrawCardioid(Graphics g, int cx, int cy, float a)
        {
            List<PointF> points = new List<PointF>();
            float scale = 40; 

            for (double t = 0; t <= 2 * Math.PI; t += 0.05)
            {
                double x = a * Math.Cos(t) * (1 + Math.Cos(t));
                double y = a * Math.Sin(t) * (1 + Math.Cos(t));

                float screenX = cx + (float)(x * scale);
                float screenY = cy - (float)(y * scale); 

                points.Add(new PointF(screenX, screenY));
            }

            if (points.Count > 1)
            {
                g.DrawLines(new Pen(Color.Red, 2), points.ToArray());
            }
        }
    }
}
