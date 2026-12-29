using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var requests = new[]
        { (Position: 1, Remaining: 4L), (Position: 2, Remaining: 4L) };
        var states = new HashSet<long>();
        foreach (var request in requests)
        {
            states.Add(request.Remaining);
        }

        Console.WriteLine($"distinct states={states.Count}");
    }
}
