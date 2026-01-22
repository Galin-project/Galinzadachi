using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var nums = Console.ReadLine().Split().Select(double.Parse).ToArray();

        Console.WriteLine("Средно: " + nums.Average());

        var moda = nums.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;
        Console.WriteLine("Мода: " + moda);

        Array.Sort(nums);
        double median = nums.Length % 2 == 0
            ? (nums[nums.Length / 2 - 1] + nums[nums.Length / 2]) / 2
            : nums[nums.Length / 2];

        Console.WriteLine("Медиана: " + median);
    }
