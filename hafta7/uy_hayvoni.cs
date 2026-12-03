
using System;

class Program
{
    static void Main()
    {
        Console.Write("Hayvon nomi: ");
        string nom = Console.ReadLine();

        Console.Write("Hayvon turi: ");
        string turi = Console.ReadLine();

        Console.Write("Hayvon yoshi: ");
        int yosh = Convert.ToInt32(Console.ReadLine());

        Console.Write("Uy hayvoni bormi? (true/false): ");
        bool bor = Convert.ToBoolean(Console.ReadLine());

        Console.WriteLine("\n===== HAYVON PROFILI =====");
        Console.WriteLine("Nomi: " + nom);
        Console.WriteLine("Turi: " + turi);
        Console.WriteLine("Yoshi: " + yosh);
        Console.WriteLine("Uy hayvoni bormi: " + bor);
    }
}
