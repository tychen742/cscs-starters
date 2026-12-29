using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        (string Id, int Urgency, long Arrival, long Version)[] current =
        { ("R8", 2, 0, 7), ("R9", 2, 1, 3), ("R10", 1, 2, 6) };
        var waiting = new PriorityQueue<string, (int Urgency, long Arrival)>();
        foreach (var ticket in current)
        {
            // Bug: version order is not original arrival order.
            waiting.Enqueue(ticket.Id, (ticket.Urgency, ticket.Version));
        }

        while (waiting.TryDequeue(out string id, out _))
        {
            Console.WriteLine(id);
        }
    }
}
