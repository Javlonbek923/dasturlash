
using System;

class Program
{
    static void Main()
    {
        int[] sonlar = { 10, 20, 30, 40, 50 };

        int yigindi = 0;

        for (int i = 0; i < sonlar.Length; i++)
        {
            yigindi += sonlar[i];
        }

        Console.WriteLine("Yig'indi: " + yigindi);
    }
}
