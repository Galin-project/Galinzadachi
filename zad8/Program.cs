using System;

class Program
{
    static void Main()
    {
        int[] count = new int[6];
        Random r = new Random();

        for (int i = 0; i < 100000; i++)
            count[r.Next(6)]++;

        for (int i = 0; i < 6; i++)
            Console.WriteLine($"{i + 1}: {(double)count[i] / 100000}");
    }
}