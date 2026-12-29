using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var slots = new[]
        { (0, 2), (2, 4), (4, 6) };
        int count = 0;
        int lastEnd = int.MinValue;
        foreach (var slot in slots)
        {
            if (slot.Item1 > lastEnd)
            {
                count++;
                lastEnd = slot.Item2;
            }
        }

        Console.WriteLine($"count={count}");
    }
}
