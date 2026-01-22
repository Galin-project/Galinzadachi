using System;

class Program
{
    static void Main()
    {
        Console.Write("Число: ");
        string num = Console.ReadLine();

        Console.Write("От система: ");
        int fromBase = int.Parse(Console.ReadLine());

        Console.Write("Към система: ");
        int toBase = int.Parse(Console.ReadLine());

        int dec = Convert.ToInt32(num, fromBase);
        string result = Convert.ToString(dec, toBase);

        Console.WriteLine("Резултат: " + result);
    }
}