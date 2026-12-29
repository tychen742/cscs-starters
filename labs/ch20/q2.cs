using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var arcs = new[]
        { ("A", "B"), ("C", "A"), ("A", "C") };
        int degree = arcs.Count(e => e.Item1 == "A" || e.Item2 == "A");
        Console.WriteLine($"out-degree A={degree}");
    }
}
