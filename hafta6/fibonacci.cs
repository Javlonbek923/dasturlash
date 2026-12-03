
using System;

class Program
{
    static int Fibonacci(int n)
    {
        if (n <= 1)
            return n;

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static void Main()
    {
        Console.Write("Son kiriting: ");
        int n = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Fibonacci: " + Fibonacci(n));
    }
}
