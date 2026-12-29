using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var active = new Dictionary<string, (string Owner, long Version)>
        { ["N"] = ("North", 4), ["S"] = ("South", 2) };
        var waiting = new PriorityQueue<(string Id, long Version), (int Urgency, long Arrival)>();
        waiting.Enqueue(("N", 1), (0, 0));
        waiting.Enqueue(("Z", 1), (1, 2));
        waiting.Enqueue(("N", 4), (2, 0));
        waiting.Enqueue(("S", 2), (2, 1));
        waiting.Enqueue(("S", 1), (3, 1));
        for (int attempt = 0; attempt < 3; attempt++)
        {
            bool found = ServeNext(active, waiting, out string owner, out int discarded);
            Console.WriteLine(found ? $"serve {owner}; discarded={discarded}" : $"empty; discarded={discarded}");
        }

        Console.WriteLine($"active={active.Count}, physical={waiting.Count}");
    }

    static bool ServeNext(Dictionary<string, (string Owner, long Version)> active, PriorityQueue<(string Id, long Version), (int Urgency, long Arrival)> waiting, out string owner, out int discarded)
    {
        // Your code starts here.
        owner = "";
        discarded = 0;
        return false;
        // Your code ends here.
    }
}
