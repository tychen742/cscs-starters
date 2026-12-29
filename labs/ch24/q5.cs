using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var candidates = new[]
        { ("A+B", 2, 8), ("C", 1, 9) };
        var best = candidates.OrderByDescending(x => x.Item2).First();
        Console.WriteLine($"plan={best.Item1}, count={best.Item2}, value={best.Item3}");
    }
}
