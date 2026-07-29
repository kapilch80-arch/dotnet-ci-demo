using Xunit;

namespace Calculator.Tests;

public class CalculatorTests
{
    private readonly Calculator _calc = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsSum(int a, int b, int expected)
    {
        Assert.Equal(expected, _calc.Add(a, b));
    }

    [Theory]
    [InlineData(5, 3, 2)]
    [InlineData(0, 4, -4)]
    public void Subtract_ReturnsDifference(int a, int b, int expected)
    {
        Assert.Equal(expected, _calc.Subtract(a, b));
    }

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-2, 5, -10)]
    public void Multiply_ReturnsProduct(int a, int b, int expected)
    {
        Assert.Equal(expected, _calc.Multiply(a, b));
    }

    [Fact]
    public void Divide_ReturnsQuotient()
    {
        Assert.Equal(4, _calc.Divide(20, 5));
    }

    [Fact]
    public void Divide_ByZero_Throws()
    {
        Assert.Throws<System.DivideByZeroException>(() => _calc.Divide(1, 0));
    }
}
