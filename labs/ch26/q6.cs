using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        long? [, ] distance =
        { { 0, 0, null }, { null, 0, 3 }, { null, null, 0 } };
        Console.WriteLine($"A->B present={distance[0, 1] > 0}, A->C present={distance[0, 2] > 0}");
    }
}
