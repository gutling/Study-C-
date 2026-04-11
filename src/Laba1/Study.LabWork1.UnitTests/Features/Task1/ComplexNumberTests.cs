using Study.LabWork1.Features.Task1;

namespace Study.LabWork1.UnitTests.Features.Task1;

[TestFixture]
public sealed class ComplexNumberTests
{
    [Test]
    public void Addition_ShouldReturnCorrectResult()
    {
        var left = new ComplexNumber(1.5, 2);
        var right = new ComplexNumber(2.5, -3);

        var result = left + right;

        Assert.That(result.Real, Is.EqualTo(4));
        Assert.That(result.Imagine, Is.EqualTo(-1));
    }

    [Test]
    public void Subtraction_ShouldReturnCorrectResult()
    {
        var left = new ComplexNumber(5, 3);
        var right = new ComplexNumber(1, 2);

        var result = left - right;

        Assert.That(result.Real, Is.EqualTo(4));
        Assert.That(result.Imagine, Is.EqualTo(1));
    }

    [Test]
    public void Multiplication_ShouldReturnCorrectResult()
    {
        var left = new ComplexNumber(1, 2);
        var right = new ComplexNumber(3, 4);

        var result = left * right;

        Assert.That(result.Real, Is.EqualTo(-5));
        Assert.That(result.Imagine, Is.EqualTo(10));
    }

    [Test]
    public void Division_ShouldReturnCorrectResult()
    {
        var left = new ComplexNumber(1, 2);
        var right = new ComplexNumber(3, 4);

        var result = left / right;

        Assert.That(result.Real, Is.EqualTo(0.44).Within(0.0001));
        Assert.That(result.Imagine, Is.EqualTo(0.08).Within(0.0001));
    }

    [Test]
    public void Division_ByZeroComplex_ShouldThrow()
    {
        var left = new ComplexNumber(1, 2);
        var right = new ComplexNumber(0, 0);

        Assert.Throws<DivideByZeroException>(() => _ = left / right);
    }

    [Test]
    public void UnaryPlus_ShouldReturnModule()
    {
        var value = new ComplexNumber(3, 4);

        var module = +value;

        Assert.That(module, Is.EqualTo(5));
    }

    [Test]
    public void UnaryMinus_ShouldReturnConjugate()
    {
        var value = new ComplexNumber(2, -7);

        var result = -value;

        Assert.That(result.Real, Is.EqualTo(2));
        Assert.That(result.Imagine, Is.EqualTo(7));
    }

    [Test]
    public void Equality_ShouldCompareByValues()
    {
        var left = new ComplexNumber(10, -2);
        var right = new ComplexNumber(10, -2);

        Assert.That(left == right, Is.True);
        Assert.That(left != right, Is.False);
        Assert.That(left.Equals(right), Is.True);
    }

    [Test]
    public void ToString_ShouldFollowRequiredFormat()
    {
        Assert.That(new ComplexNumber(1.01, 2).ToString(), Is.EqualTo("1.01 + 2i"));
        Assert.That(new ComplexNumber(3, 0).ToString(), Is.EqualTo("3"));
        Assert.That(new ComplexNumber(0, 4).ToString(), Is.EqualTo("4i"));
        Assert.That(new ComplexNumber(0, -4).ToString(), Is.EqualTo("-4i"));
    }
}
