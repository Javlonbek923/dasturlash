
using System;

class Program
{
    static void Main()
    {
        Console.Write("Hisob summasini kiriting: ");
        double narx = Convert.ToDouble(Console.ReadLine());

        Console.Write("Chegirma kodini kiriting: ");
        string kod = Console.ReadLine();

        if (kod == "STUDENT10")
        {
            narx = narx * 0.9;
            Console.WriteLine("10% chegirma berildi!");
        }
        else
        {
            Console.WriteLine("Chegirma mavjud emas.");
        }

        Console.WriteLine("Yakuniy hisob: " + narx);
    }
}
