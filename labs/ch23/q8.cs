using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] amounts =
        { 2, 0, 2, 1 };
        int[] counts = new int[3];
        foreach (int value in amounts)
        {
            counts[value] = 1;
        }

        var sorted = new List<int>();
        for (int value = 0; value < counts.Length; value++)
        {
            for (int k = 0; k < counts[value]; k++)
            {
                sorted.Add(value);
            }
        }

        Console.WriteLine(string.Join(",", sorted));
    }
}
