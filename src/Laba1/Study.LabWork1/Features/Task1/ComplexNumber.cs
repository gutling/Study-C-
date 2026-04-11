using System.Globalization;
#nullable enable

namespace Study.LabWork1.Features.Task1;

public sealed class ComplexNumber : IEquatable<ComplexNumber>
{
    public double Real { get; }

    public double Imagine { get; }

    public ComplexNumber(double real, double imagine)
    {
        Real = real;
        Imagine = imagine;
    }

    public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right) =>
        new(left.Real + right.Real, left.Imagine + right.Imagine);

    public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right) =>
        new(left.Real - right.Real, left.Imagine - right.Imagine);

    public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right)
    {
        var real = (left.Real * right.Real) - (left.Imagine * right.Imagine);
        var imagine = (left.Real * right.Imagine) + (left.Imagine * right.Real);

        return new ComplexNumber(real, imagine);
    }

    public static ComplexNumber operator /(ComplexNumber left, ComplexNumber right)
    {
        var denominator = (right.Real * right.Real) + (right.Imagine * right.Imagine);

        if (denominator == 0)
        {
            throw new DivideByZeroException("Нельзя делить на комплексное число 0 + 0i.");
        }

        var real = ((left.Real * right.Real) + (left.Imagine * right.Imagine)) / denominator;
        var imagine = ((left.Imagine * right.Real) - (left.Real * right.Imagine)) / denominator;

        return new ComplexNumber(real, imagine);
    }

    public static double operator +(ComplexNumber value) =>
        Math.Sqrt((value.Real * value.Real) + (value.Imagine * value.Imagine));

    public static ComplexNumber operator -(ComplexNumber value) =>
        new(value.Real, -value.Imagine);

    public static bool operator ==(ComplexNumber? left, ComplexNumber? right) =>
        Equals(left, right);

    public static bool operator !=(ComplexNumber? left, ComplexNumber? right) =>
        !Equals(left, right);

    public bool Equals(ComplexNumber? other)
    {
        if (other is null)
        {
            return false;
        }

        return Real.Equals(other.Real) && Imagine.Equals(other.Imagine);
    }

    public override bool Equals(object? obj) => obj is ComplexNumber other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Real, Imagine);

    public override string ToString()
    {
        if (Real == 0 && Imagine == 0)
        {
            return "0";
        }

        if (Imagine == 0)
        {
            return FormatNumber(Real);
        }

        if (Real == 0)
        {
            return $"{FormatImaginaryOnly(Imagine)}i";
        }

        var sign = Imagine < 0 ? "-" : "+";
        var imagAbs = Math.Abs(Imagine);

        return $"{FormatNumber(Real)} {sign} {FormatNumber(imagAbs)}i";
    }

    private static string FormatImaginaryOnly(double value)
    {
        if (value < 0)
        {
            return $"-{FormatNumber(Math.Abs(value))}";
        }

        return FormatNumber(value);
    }

    private static string FormatNumber(double value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}
