using System;
using System.Drawing;
using System.Windows.Forms;

namespace CircleAndSquare
{
    public class Form1 : Form
    {
        public Form1()
        {
            Text = "Фігури";
            ClientSize = new Size(284, 262);

            AddButton("Коло", 1, () => new Circle(this, 90, 90, 60));
            AddButton("Ромб", 97, () => new Rhomb(this, 90, 90, 140, 80));
            AddButton("Квадрат", 193, () => new Square(this, 90, 90, 120));
        }

        // Створює кнопку, яка будує фігуру та рухає її
        private void AddButton(string text, int x, Func<Figure> createFigure)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, 2);
            button.Size = new Size(90, 25);
            button.Click += (sender, e) =>
            {
                Figure figure = createFigure();
                figure.MoveRight();   // поліморфний виклик
            };
            Controls.Add(button);
        }
    }
}
