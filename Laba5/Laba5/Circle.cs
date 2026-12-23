using System.Drawing;
using System.Windows.Forms;

namespace CircleAndSquare
{
    public class Circle : Figure
    {
        private readonly int radius;

        public Circle(Form form, int centerX, int centerY, int radius)
            : base(form, centerX, centerY)
        {
            this.radius = radius;
        }

        public override void DrawBlack()
        {
            Draw(Color.Black);
        }

        public override void HideDrawingBackGround()
        {
            Draw(form.BackColor);
        }

        private void Draw(Color color)
        {
            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(color))
            {
                // Лівий верхній кут прямокутника, в який вписане коло
                g.DrawEllipse(pen, centerX - radius, centerY - radius,
                              2 * radius, 2 * radius);
            }
        }
    }
}
