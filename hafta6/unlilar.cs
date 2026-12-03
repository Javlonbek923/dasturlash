
using System;

class Program
{
    static void Main()
    {
        Console.Write("Matn kiriting: ");
        string matn = Console.ReadLine().ToLower();

        string unlilar = "aeiouoʻ";

        int hisob = 0;

        foreach (char harf in matn)
        {
            if (unlilar.Contains(harf))
            {
                hisob++;
            }
        }

        Console.WriteLine("Unlilar soni: " + hisob);
    }
}
