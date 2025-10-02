using System.Security.Cryptography.X509Certificates;

public static class FibonacciCalculator
{
    public static int GetFibonacci(int n)
    {
        if (n < 0)
            throw new ArgumentException("Input must be a non-negative integer.");
        if (n == 0) return 0;
        if (n == 1) return 1;
        return GetFibonacci(n - 1) + GetFibonacci(n - 2);
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a non-negative integer to calculate its Fibonacci number:");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 0)
        {
            int result = FibonacciCalculator.GetFibonacci(n);
            Console.WriteLine($"Fibonacci({n}) = {result}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a non-negative integer.");
        }
    }
}