
using System;

class Program
{
    static void Main()
    {
        Console.Write("Birinchi son: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Amal (+, -, *, /): ");
        string amal = Console.ReadLine();

        Console.Write("Ikkinchi son: ");
        double b = Convert.ToDouble(Console.ReadLine());

        switch (amal)
        {
            case "+":
                Console.WriteLine(a + b);
                break;

            case "-":
                Console.WriteLine(a - b);
                break;

            case "*":
                Console.WriteLine(a * b);
                break;

            case "/":
                if (b != 0)
                    Console.WriteLine(a / b);
                else
                    Console.WriteLine("Nolga bo'lish mumkin emas!");
                break;

            default:
                Console.WriteLine("Noto'g'ri amal!");
                break;
        }
    }
}
