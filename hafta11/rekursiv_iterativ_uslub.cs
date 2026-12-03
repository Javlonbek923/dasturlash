
using System;

class Program
{
    static long Rekursiv(int n)
    {
        if (n <= 1)
            return 1;

        return n * Rekursiv(n - 1);
    }

    static long Iterativ(int n)
    {
        long natija = 1;

        for (int i = 1; i <= n; i++)
        {
            natija *= i;
        }

        return natija;
    }

    static void Main()
    {
        Console.Write("Son kiriting: ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n < 0 || n > 20)
        {
            Console.WriteLine("0 dan 20 gacha son kiriting!");
            return;
        }

        Console.WriteLine("Rekursiv: " + Rekursiv(n));
        Console.WriteLine("Iterativ: " + Iterativ(n));
    }
}
