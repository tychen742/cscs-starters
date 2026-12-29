using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var queued = new[]
        { ("Lab", 5L), ("Lab", 6L) };
        var current = new Dictionary<string, long>
        { ["Lab"] = 5 };
        foreach (var entry in queued)
        {
            Console.WriteLine($"{entry.Item1} {entry.Item2}: settle");
        }
    }
}
