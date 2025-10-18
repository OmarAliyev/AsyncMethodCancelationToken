
class Program
{
    public delegate double CalcDelegate(double a, double b);

    static async Task Main(string[] args)
    {
        double num1 = 15;
        double num2 = 3;

        Calculator calc = new Calculator();

        var tasks = new[]
        {
            RunAsync(calc.Add, num1, num2, "Sum"),
            RunAsync(calc.Subtract, num1, num2, "Subtract"),
            RunAsync(calc.Multiply, num1, num2, "Multiply"),
            RunAsync(calc.Divide, num1, num2, "Divide")
        };

        Console.WriteLine("Main thread continues...");

        await Task.WhenAll(tasks);
    }

    static async Task RunAsync(CalcDelegate del, double a, double b, string name)
    {
        double result = await Task.Run(() => del(a, b));
        Console.WriteLine($"{name} result: {result}");
    }
}

public class Calculator
{
    public double Add(double a, double b) => a + b;
    public double Subtract(double a, double b) => a - b;
    public double Multiply(double a, double b) => a * b;
    public double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("You can not divide to zero");
        return a / b;
    }
}
