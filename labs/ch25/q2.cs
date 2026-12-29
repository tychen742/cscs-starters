using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var cache = new Dictionary<int, long>
        { [5] = 5 };
        int computations = 0;
        computations++;
        long value = 5;
        cache[5] = value;
        Console.WriteLine($"value={value}, computations={computations}");
    }
}
