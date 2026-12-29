using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        long? [] distance =
        { 0, 4, 2, null };
        var edge = (From: 3, To: 2, Weight: -20L);
        long candidate = (distance[edge.From] ?? 0) + edge.Weight;
        if (candidate < distance[edge.To])
        {
            distance[edge.To] = candidate;
        }

        Console.WriteLine($"C={distance[2]}, Remote={distance[3]?.ToString() ?? "unreachable"}");
    }
}
