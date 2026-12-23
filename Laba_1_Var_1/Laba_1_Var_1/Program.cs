#nullable disable
using System;
using System.Globalization;
using System.Text;

namespace Lab1.Task1
{
    // Безпечне зчитування чисел з консолі
    static class InputHelper
    {
        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                if (s == null) throw new InvalidOperationException("Ввід завершено.");

                // Приймаємо і кому, і крапку
                if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out double value)
                    && !double.IsNaN(value) && !double.IsInfinity(value))
                    return value;

                Console.WriteLine("Помилка: введіть число.");
            }
        }
    }

    class Polygon
    {
        private const double Eps = 1e-9;

        // Закриті поля: координати вершин
        private double[] x;
        private double[] y;

        public Polygon(double[] xs, double[] ys)
        {
            SetVertices(xs, ys);
        }

        // Властивості тільки для читання
        public int Count { get { return x.Length; } }
        public double Perimeter { get { return GetPerimeter(); } }
        public double Area { get { return GetArea(); } }

        // Індексатор: довжина i-ї сторони (нумерація з 0)
        public double this[int i]
        {
            get
            {
                if (i < 0 || i >= Count)
                    throw new ArgumentOutOfRangeException(nameof(i), "Немає такої сторони.");

                int j = (i + 1) % Count;   // наступна вершина, після останньої - перша
                double dx = x[j] - x[i];
                double dy = y[j] - y[i];
                return Math.Sqrt(dx * dx + dy * dy);
            }
        }

        public double GetPerimeter()
        {
            double sum = 0;
            for (int i = 0; i < Count; i++)
                sum += this[i];
            return sum;
        }

        // Формула площі Гаусса ("шнурування")
        public double GetArea()
        {
            return ShoelaceArea(x, y);
        }

        private static double ShoelaceArea(double[] xs, double[] ys)
        {
            double sum = 0;
            for (int i = 0; i < xs.Length; i++)
            {
                int j = (i + 1) % xs.Length;
                sum += xs[i] * ys[j] - xs[j] * ys[i];
            }
            return Math.Abs(sum) / 2;
        }

        // Перевірка та збереження вершин
        private void SetVertices(double[] xs, double[] ys)
        {
            if (xs == null || ys == null || xs.Length != ys.Length || xs.Length < 3)
                throw new ArgumentException("Потрібно щонайменше 3 вершини.");

            for (int i = 0; i < xs.Length; i++)
            {
                int j = (i + 1) % xs.Length;
                if (Math.Abs(xs[i] - xs[j]) < Eps && Math.Abs(ys[i] - ys[j]) < Eps)
                    throw new ArgumentException("Сусідні вершини не можуть збігатися.");
            }

            if (ShoelaceArea(xs, ys) < Eps)
                throw new ArgumentException("Площа нульова: перевірте вершини та їх порядок.");

            // Копії масивів, щоб їх не можна було змінити ззовні
            x = (double[])xs.Clone();
            y = (double[])ys.Clone();
        }

        public static Polygon Input()
        {
            while (true)
            {
                double n = InputHelper.ReadDouble("Кількість вершин (3-100): ");
                if (n < 3 || n > 100 || n != Math.Floor(n))
                {
                    Console.WriteLine("Потрібне ціле число від 3 до 100.");
                    continue;
                }

                double[] xs = new double[(int)n];
                double[] ys = new double[(int)n];
                Console.WriteLine("Вводьте вершини по порядку обходу контуру.");
                for (int i = 0; i < xs.Length; i++)
                {
                    xs[i] = InputHelper.ReadDouble($"x[{i}] = ");
                    ys[i] = InputHelper.ReadDouble($"y[{i}] = ");
                }

                try { return new Polygon(xs, ys); }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
            }
        }

        public void Output()
        {
            Console.WriteLine("\nВершини:");
            for (int i = 0; i < Count; i++)
                Console.WriteLine($"  P{i} ({x[i]}; {y[i]})");

            Console.WriteLine("Сторони:");
            for (int i = 0; i < Count; i++)
                Console.WriteLine($"  [{i}] P{i}-P{(i + 1) % Count} = {this[i]:F3}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Polygon p = Polygon.Input();
            p.Output();
            Console.WriteLine($"Периметр: {p.Perimeter:F3}");
            Console.WriteLine($"Площа: {p.Area:F3}");
        }
    }
}