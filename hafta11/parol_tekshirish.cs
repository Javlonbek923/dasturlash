
using System;

class Program
{
    static void Main()
    {
        Console.Write("Parol kiriting: ");
        string parol = Console.ReadLine();

        string belgilar = "!@#$%";
        bool bor = false;

        foreach (char belgi in parol)
        {
            if (belgilar.Contains(belgi))
            {
                bor = true;
                break;
            }
        }

        if (bor)
        {
            Console.WriteLine("Parolda maxsus belgi mavjud!");
        }
        else
        {
            Console.WriteLine("Parolda maxsus belgi yo'q!");
        }
    }
}
