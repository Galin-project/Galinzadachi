using System;

class Program
{
    static void Main()
    {
        var c = Console.ReadLine().Split();
        double a = double.Parse(c[0]);
        double b = double.Parse(c[1]);
        double d = double.Parse(c[2]);

        double D = bb - 4ad;

        if (D < 0)
            Console.WriteLine("Няма реални корени");
        else
        {
            double x1 = (-b + Math.Sqrt(D)) / (2a);
            double x2 = (-b - Math.Sqrt(D)) / (2 * a);
            Console.WriteLine($"{x1} {x2}");
        }
    }
}
