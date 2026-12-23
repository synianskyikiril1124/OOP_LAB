using System.Windows.Forms;

namespace CircleAndSquare
{
    // Абстрактна фігура: все спільне для кола, квадрата та ромба
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;
        protected readonly Form form;   // форма, на якій малюємо

        protected Figure(Form form, int centerX, int centerY)
        {
            this.form = form;
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();

        // Не virtual: рух однаковий для всіх фігур і не переозначається
        public void MoveRight()
        {
            for (int step = 0; step < 42; step++)
            {
                DrawBlack();
                System.Threading.Thread.Sleep(100);
                HideDrawingBackGround();
                centerX++;
            }
        }
    }
}
