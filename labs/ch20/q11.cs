using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var distance = new Dictionary<string, int>
        { ["A"] = 0, ["B"] = 1 };
        string target = "Remote";
        string[] path = new[]
        { target };
        Console.WriteLine($"route length={path.Length}");
    }
}
