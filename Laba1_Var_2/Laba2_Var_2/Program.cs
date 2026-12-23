#nullable disable
using System;
using System.Globalization;
using System.Text;

namespace Lab1.Task2
{
    static class InputHelper
    {
        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s == null) throw new InvalidOperationException("Ввід завершено.");

                if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out double value)
                    && !double.IsNaN(value) && !double.IsInfinity(value))
                    return value;

                Console.WriteLine("Помилка: введіть число.");
            }
        }

        public static double ReadPositive(string prompt)
        {
            while (true)
            {
                double value = ReadDouble(prompt);
                if (value > 0) return value;
                Console.WriteLine("Значення має бути додатним.");
            }
        }
    }

    // Базовий клас: круг
    class TDisk
    {
        protected const double Eps = 1e-9;

        private double radius;

        public double X { get; set; }
        public double Y { get; set; }

        public double Radius
        {
            get { return radius; }
            set
            {
                if (!(value > 0) || double.IsInfinity(value))
                    throw new ArgumentException("Радіус має бути додатним числом.");
                radius = value;
            }
        }

        // Конструктор без параметрів
        public TDisk() : this(0, 0, 1) { }

        // Конструктор з параметрами
        public TDisk(double x, double y, double radius)
        {
            X = x;
            Y = y;
            Radius = radius;
        }

        // Конструктор копіювання
        public TDisk(TDisk other) : this(other.X, other.Y, other.Radius) { }

        public override string ToString()
        {
            return $"Круг: центр ({X}; {Y}), радіус {Radius}";
        }

        public virtual void Input()
        {
            X = InputHelper.ReadDouble("x центра = ");
            Y = InputHelper.ReadDouble("y центра = ");
            Radius = InputHelper.ReadPositive("радіус = ");
        }

        public void Output()
        {
            Console.WriteLine(this);   // викликає ToString()
        }

        public virtual double Area()
        {
            return Math.PI * Radius * Radius;
        }

        // Точка на межі теж вважається належною
        public virtual bool Contains(double px, double py)
        {
            double dx = px - X, dy = py - Y;
            return Math.Sqrt(dx * dx + dy * dy) <= Radius + Eps;
        }

        // круг * число
        public static TDisk operator *(TDisk d, double k)
        {
            return new TDisk(d.X, d.Y, d.Radius * k);
        }

        // число * круг
        public static TDisk operator *(double k, TDisk d)
        {
            return d * k;
        }
    }

    // Клас-нащадок: куля
    class TBall : TDisk
    {
        public double Z { get; set; }

        public TBall() : this(0, 0, 0, 1) { }

        public TBall(double x, double y, double z, double radius) : base(x, y, radius)
        {
            Z = z;
        }

        public TBall(TBall other) : base(other)
        {
            Z = other.Z;
        }

        public override string ToString()
        {
            return $"Куля: центр ({X}; {Y}; {Z}), радіус {Radius}";
        }

        public override void Input()
        {
            base.Input();
            Z = InputHelper.ReadDouble("z центра = ");
        }

        // Для кулі "площа" - це площа поверхні
        public override double Area()
        {
            return 4 * base.Area();
        }

        public double Volume()
        {
            return 4.0 / 3.0 * Math.PI * Math.Pow(Radius, 3);
        }

        public bool Contains(double px, double py, double pz)
        {
            double dx = px - X, dy = py - Y, dz = pz - Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz) <= Radius + Eps;
        }

        // Точка з двома координатами лежить у площині z = 0
        public override bool Contains(double px, double py)
        {
            return Contains(px, py, 0);
        }

        public static TBall operator *(TBall b, double k)
        {
            return new TBall(b.X, b.Y, b.Z, b.Radius * k);
        }

        public static TBall operator *(double k, TBall b)
        {
            return b * k;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Круг ===");
            TDisk disk = new TDisk();
            disk.Input();
            disk.Output();
            Console.WriteLine($"Площа: {disk.Area():F3}");

            double px = InputHelper.ReadDouble("x точки = ");
            double py = InputHelper.ReadDouble("y точки = ");
            Console.WriteLine(disk.Contains(px, py) ? "Точка належить кругу" : "Точка не належить кругу");

            double k = InputHelper.ReadPositive("Множник k = ");
            Console.WriteLine($"круг * k: {disk * k}");
            Console.WriteLine($"k * круг: {k * disk}");
            Console.WriteLine($"Копія: {new TDisk(disk)}");

            Console.WriteLine("\n=== Куля ===");
            TBall ball = new TBall();
            ball.Input();
            ball.Output();
            Console.WriteLine($"Площа поверхні: {ball.Area():F3}");
            Console.WriteLine($"Об'єм: {ball.Volume():F3}");

            px = InputHelper.ReadDouble("x точки = ");
            py = InputHelper.ReadDouble("y точки = ");
            double pz = InputHelper.ReadDouble("z точки = ");
            Console.WriteLine(ball.Contains(px, py, pz) ? "Точка належить кулі" : "Точка не належить кулі");

            Console.WriteLine($"куля * k: {ball * k}");
            Console.WriteLine($"k * куля: {k * ball}");
            Console.WriteLine($"Копія: {new TBall(ball)}");

            // Поліморфізм: посилання базового типу, об'єкт - нащадок
            TDisk shape = ball;
            Console.WriteLine($"\nЧерез TDisk: {shape}, Area = {shape.Area():F3}");
        }
    }
}