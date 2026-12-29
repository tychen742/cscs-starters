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
        string[] neighbors =
        { "A", "C", "D" };
        foreach (string n in neighbors)
        {
            distance[n] = distance["B"];
        }

        Console.WriteLine($"C={distance["C"]}, D={distance["D"]}, A={distance["A"]}");
    }
}
