
using System;

class Program
{
    static void Main()
    {
        int[] sonlar = { 2, 5, 8, 11, 14, 17, 20 };

        Console.WriteLine("Juft sonlar:");

        foreach (int son in sonlar)
        {
            if (son % 2 == 0)
            {
                Console.WriteLine(son);
            }
        }
    }
}
