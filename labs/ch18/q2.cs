using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var requests = new[]
        { ("Routine", 5), ("Urgent", 1), ("Review", 3) };
        var queue = new PriorityQueue<string, int>();
        foreach (var r in requests)
        {
            queue.Enqueue(r.Item1, -r.Item2);
        }

        while (queue.TryDequeue(out string id, out int priority))
        {
            Console.WriteLine(id);
        }
    }
}
