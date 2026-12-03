
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        int sirliSon = random.Next(1, 101);

        bool topildi = false;

        for (int i = 1; i <= 7; i++)
        {
            Console.Write("Sonni toping (1-100): ");
            int taxmin = Convert.ToInt32(Console.ReadLine());

            if (taxmin == sirliSon)
            {
                Console.WriteLine("Tabriklaymiz! Topdingiz!");
                topildi = true;
                break;
            }
            else if (taxmin < sirliSon)
            {
                Console.WriteLine("Kattaroq son kiriting!");
            }
            else
            {
                Console.WriteLine("Kichikroq son kiriting!");
            }
        }

        if (!topildi)
        {
            Console.WriteLine("Ishdan chiqdingiz!");
            Console.WriteLine("Sirli son: " + sirliSon);
        }
    }
}
