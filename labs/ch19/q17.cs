using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var active = new Dictionary<string, string>
        { ["R1"] = "Dock", ["R2"] = "Sales", ["R3"] = "Warehouse" };
        var waiting = new PriorityQueue<string, int>();
        waiting.Enqueue("R1", 0);
        waiting.Enqueue("R2", 1);
        waiting.Enqueue("R3", 2);
        // Your code starts here.
        // Cancel R2 here.
        // Your code ends here.
        Console.WriteLine($"active={active.Count}, physical={waiting.Count}");
        Console.WriteLine($"R2 active={active.ContainsKey("R2")}");
    }
}
