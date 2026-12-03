
using System;

class Program
{
    static void Main()
    {
        int[] sonlar = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write((i + 1) + "-sonni kiriting: ");
            sonlar[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Massiv elementlari:");

        foreach (int son in sonlar)
        {
            Console.WriteLine(son);
        }
    }
}
