using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var workloads = new[]
        { ("Small", 2), ("Large", 9), ("Medium", 5) };
        var queue = new PriorityQueue<string, int>();
        foreach (var w in workloads)
        {
            queue.Enqueue(w.Item1, w.Item2);
        }

        while (queue.TryDequeue(out string id, out int priority))
        {
            Console.WriteLine(id);
        }
    }
}
