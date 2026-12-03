
using System;

class Program
{
    static void Main()
    {
        int[] ballar = { 80, 60, 90, 50, 70 };

        int yigindi = 0;

        foreach (int ball in ballar)
        {
            yigindi += ball;
        }

        double ortacha = (double)yigindi / ballar.Length;

        int past = 0;

        foreach (int ball in ballar)
        {
            if (ball < ortacha)
            {
                past++;
            }
        }

        Console.WriteLine("O'rtacha ball: " + ortacha);
        Console.WriteLine("Past ball olganlar: " + past);
    }
}
