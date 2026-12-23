using System;
using System.Numerics;

class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
{
    private readonly BigInteger nom;
    private readonly BigInteger denom;

    public BigInteger Nom { get { return nom; } }
    public BigInteger Denom { get { return denom; } }

    // Головний конструктор: перевірка, знак, скорочення
    public MyFrac(BigInteger nom, BigInteger denom)
    {
        if (denom.IsZero)
            throw new DivideByZeroException("Знаменник не може бути нулем.");

        if (denom.Sign < 0)
        {
            nom = -nom;
            denom = -denom;
        }

        BigInteger gcd = BigInteger.GreatestCommonDivisor(nom, denom);
        this.nom = nom / gcd;
        this.denom = denom / gcd;
    }

    public MyFrac(int nom, int denom)
        : this((BigInteger)nom, (BigInteger)denom) { }

    // Ціле число
    public MyFrac(BigInteger whole) : this(whole, BigInteger.One) { }

    // Копіювання
    public MyFrac(MyFrac other) : this(other.nom, other.denom) { }

    public MyFrac Add(MyFrac that)
    {
        return new MyFrac(nom * that.denom + denom * that.nom, denom * that.denom);
    }

    public MyFrac Subtract(MyFrac that)
    {
        return new MyFrac(nom * that.denom - denom * that.nom, denom * that.denom);
    }

    public MyFrac Multiply(MyFrac that)
    {
        return new MyFrac(nom * that.nom, denom * that.denom);
    }

    public MyFrac Divide(MyFrac that)
    {
        if (that.nom.IsZero)
            throw new DivideByZeroException("Ділення дробу на нуль.");
        return new MyFrac(nom * that.denom, denom * that.nom);
    }

    // Знаменники додатні, тому можна порівнювати "навхрест"
    public int CompareTo(MyFrac that)
    {
        if (that == null) return 1;
        return (nom * that.denom).CompareTo(that.nom * denom);
    }

    public override string ToString()
    {
        return nom + "/" + denom;
    }
}
