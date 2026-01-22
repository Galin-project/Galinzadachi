using System;

class Program
{
    static long Fact(long n) => n <= 1 ? 1 : n * Fact(n - 1);

    static void Main()
    {
        long n = long.Parse(Console.ReadLine());
        long k = long.Parse(Console.ReadLine());

        Console.WriteLine("Пермутации: " + Fact(n));
        Console.WriteLine("Комбинации: " + Fact(n) / (Fact(k) * Fact(n - k)));
        Console.WriteLine("Вариации: " + Fact(n) / Fact(n - k));
    }
}