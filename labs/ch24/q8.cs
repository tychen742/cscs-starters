using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var roots = new Dictionary<string, string>
        { ["HQ"] = "HQ", ["Shop"] = "HQ", ["Lab"] = "Lab" };
        var candidates = new[]
        { ("HQ", "Shop"), ("Shop", "Lab") };
        foreach (var e in candidates)
        {
            Console.WriteLine($"{e.Item1}-{e.Item2}: {(e.Item1 != e.Item2 ? "accept" : "cycle")}");
        }
    }
}
