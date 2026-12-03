
using System;

class Program
{
    static void Main()
    {
        int[,] baholar =
        {
            { 80, 90, 70 },
            { 75, 85, 95 },
            { 60, 70, 80 }
        };

        for (int fan = 0; fan < 3; fan++)
        {
            int yigindi = 0;

            for (int talaba = 0; talaba < 3; talaba++)
            {
                yigindi += baholar[talaba, fan];
            }

            double ortacha = yigindi / 3.0;

            Console.WriteLine(
                (fan + 1) + "-fan o'rtachasi: " + ortacha);
        }
    }
}
