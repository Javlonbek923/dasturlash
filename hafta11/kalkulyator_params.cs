
using System;

class Program
{
    static int EngKatta(params int[] sonlar)
    {
        int max = sonlar[0];

        foreach (int son in sonlar)
        {
            if (son > max)
            {
                max = son;
            }
        }

        return max;
    }

    static void Main()
    {
        Console.WriteLine("Eng katta son: " +
            EngKatta(12, 45, 23, 89, 34, 100));
    }
}
