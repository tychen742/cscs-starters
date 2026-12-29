using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var active = new Dictionary<string, (string Owner, long Version)>
        { ["D"] = ("Dock", 4), ["E"] = ("East", 2) };
        var waiting = new PriorityQueue<(string Id, long Version), int>();
        waiting.Enqueue(("X", 1), 0);
        waiting.Enqueue(("D", 1), 1);
        waiting.Enqueue(("D", 4), 2);
        waiting.Enqueue(("E", 2), 3);
        int skipped = 0;
        string served = "none";
        while (waiting.TryDequeue(out var entry, out _))
        {
            // Bug: this claims a record before checking whether its version is current.
            if (active.Remove(entry.Id, out var record))
            {
                served = record.Owner;
                break;
            }

            skipped++;
        }

        Console.WriteLine($"served={served}, skipped={skipped}");
        Console.WriteLine($"active={active.Count}, physical={waiting.Count}");
    }
}
