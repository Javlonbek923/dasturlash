
using System;

class Program
{
    static void Main()
    {
        double[] harorat = new double[7];

        for (int i = 0; i < 7; i++)
        {
            Console.Write((i + 1) + "-kun harorati: ");
            harorat[i] = Convert.ToDouble(Console.ReadLine());
        }

        double max = harorat[0];
        double min = harorat[0];

        int issiqKun = 1;
        int sovuqKun = 1;

        for (int i = 1; i < 7; i++)
        {
            if (harorat[i] > max)
            {
                max = harorat[i];
                issiqKun = i + 1;
            }

            if (harorat[i] < min)
            {
                min = harorat[i];
                sovuqKun = i + 1;
            }
        }

        Console.WriteLine("Eng issiq kun: " + issiqKun);
        Console.WriteLine("Eng yuqori harorat: " + max);

        Console.WriteLine("Eng sovuq kun: " + sovuqKun);
        Console.WriteLine("Eng past harorat: " + min);
    }
}
