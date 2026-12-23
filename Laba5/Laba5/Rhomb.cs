using System.Drawing;
using System.Windows.Forms;

namespace CircleAndSquare
{
    public class Rhomb : Figure
    {
        private readonly int horDiagLen;
        private readonly int vertDiagLen;

        public Rhomb(Form form, int centerX, int centerY,
                     int horDiagLen, int vertDiagLen)
            : base(form, centerX, centerY)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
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
            Point[] points =
            {
                new Point(centerX, centerY - vertDiagLen / 2),   // верхня
                new Point(centerX + horDiagLen / 2, centerY),    // права
                new Point(centerX, centerY + vertDiagLen / 2),   // нижня
                new Point(centerX - horDiagLen / 2, centerY)     // ліва
            };

            using (Graphics g = form.CreateGraphics())
            using (Pen pen = new Pen(color))
            {
                g.DrawPolygon(pen, points);
            }
        }
    }
}
