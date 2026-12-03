
using System;

class Program
{
    static double Ortacha(params double[] sonlar)
    {
        double yigindi = 0;

        foreach (double son in sonlar)
        {
            yigindi += son;
        }

        return yigindi / sonlar.Length;
    }

    static void Main()
    {
        double natija = Ortacha(10, 20, 30, 40, 50);

        Console.WriteLine("O'rtacha: " + natija);
    }
}
