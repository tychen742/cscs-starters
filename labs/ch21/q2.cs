using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] expenses =
        { 2_000_000_000, 2_000_000_000 };
        int total = 0;
        foreach (int cents in expenses)
        {
            total += cents;
        }

        Console.WriteLine($"total={total}");
    }
}
