namespace Calculator;

/// <summary>
/// A tiny arithmetic helper used to demonstrate a CI pipeline
/// (build → test → scan → publish) on a .NET Core project.
/// </summary>
public class Calculator
{
    public int Add(int a, int b) => a + b;

    public int Subtract(int a, int b) => a - b;

    public int Multiply(int a, int b) => a * b;

    public int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new System.DivideByZeroException("Cannot divide by zero.");
        }

        return a / b;
    }
}
