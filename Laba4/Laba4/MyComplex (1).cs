using System;
using System.Globalization;

class MyComplex : IMyNumber<MyComplex>
{
    private readonly double re;
    private readonly double im;

    public double Re { get { return re; } }
    public double Im { get { return im; } }

    public MyComplex(double re, double im)
    {
        this.re = re;
        this.im = im;
    }

    public MyComplex() : this(0, 0) { }

    // Дійсне число
    public MyComplex(double re) : this(re, 0) { }

    // Копіювання
    public MyComplex(MyComplex other) : this(other.re, other.im) { }

    public MyComplex Add(MyComplex that)
    {
        return new MyComplex(re + that.re, im + that.im);
    }

    public MyComplex Subtract(MyComplex that)
    {
        return new MyComplex(re - that.re, im - that.im);
    }

    public MyComplex Multiply(MyComplex that)
    {
        return new MyComplex(re * that.re - im * that.im,
                             re * that.im + im * that.re);
    }

    public MyComplex Divide(MyComplex that)
    {
        double d = that.re * that.re + that.im * that.im;
        if (d == 0)
            throw new DivideByZeroException("Ділення комплексного числа на нуль.");

        return new MyComplex((re * that.re + im * that.im) / d,
                             (im * that.re - re * that.im) / d);
    }

    public override string ToString()
    {
        // Додавання 0.0 перетворює "-0" на "0"
        string r = (re + 0.0).ToString(CultureInfo.InvariantCulture);
        string i = (im + 0.0).ToString(CultureInfo.InvariantCulture);
        string sign = im < 0 ? "" : "+";   // мінус уже є в самому числі
        return r + sign + i + "i";
    }
}
