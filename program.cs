using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Factorial of {n} (recursive) = {FactorialRecursive(n)}");
        Console.WriteLine($"Factorial of {n} (iterative) = {FactorialIterative(n)}");
    }

    static long FactorialRecursive(int n)
    {
        if (n <= 1)
            return 1;
        return n * FactorialRecursive(n - 1);
    }

    static long FactorialIterative(int n)
    {
        long result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}
