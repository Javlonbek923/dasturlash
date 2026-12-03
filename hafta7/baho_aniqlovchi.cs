
using System;

class Program
{
    static void Main()
    {
        Console.Write("Ball kiriting: ");
        int ball = Convert.ToInt32(Console.ReadLine());

        if (ball >= 86 && ball <= 100)
            Console.WriteLine("5 baho");
        else if (ball >= 71 && ball <= 85)
            Console.WriteLine("4 baho");
        else if (ball >= 55 && ball <= 70)
            Console.WriteLine("3 baho");
        else if (ball >= 0 && ball < 55)
            Console.WriteLine("2 baho");
        else
            Console.WriteLine("Noto'g'ri ball!");
    }
}
