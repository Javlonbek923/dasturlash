
using System;

class Program
{
    static void Main()
    {
        int[] vazifalar = { 3, 5, 2, 8, 4, 6, 1 };

        int max = vazifalar[0];
        int kun = 1;

        for (int i = 1; i < vazifalar.Length; i++)
        {
            if (vazifalar[i] > max)
            {
                max = vazifalar[i];
                kun = i + 1;
            }
        }

        Console.WriteLine("Eng ko'p vazifa bajarilgan kun: " + kun);
        Console.WriteLine("Vazifalar soni: " + max);
    }
}
