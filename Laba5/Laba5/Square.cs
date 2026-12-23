using System.Drawing;
using System.Windows.Forms;

namespace CircleAndSquare
{
    public class Square : Figure
    {
        private readonly int sideLength;

        public Square(Form form, int centerX, int centerY, int sideLength)
            : base(form, centerX, centerY)
        {
            this.sideLength = sideLength;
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
            int half = sideLength / 2;

            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(color))
            {
                g.DrawRectangle(pen, centerX - half, centerY - half,
                                sideLength, sideLength);
            }
        }
    }
}
