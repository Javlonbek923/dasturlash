
using System;

class Program
{
    static void Main()
    {
        Console.Write("Son kiriting: ");
        int son = Convert.ToInt32(Console.ReadLine());

        string natija = son % 2 == 0 ? "Juft son" : "Toq son";

        Console.WriteLine(natija);
    }
}
