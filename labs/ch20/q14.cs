using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var components = new List<string[]>
        { new[]
            { "A", "B", "C", "D" } };
        string[] labels =
        { "A", "B", "C", "D", "Remote" };
        Console.WriteLine(string.Join(",", components.Select(x => x.Length)));
    }
}
