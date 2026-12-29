using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] amounts =
        { 100, 200, 400 };
        int lower = 3;
        int target = 500;
        bool found = amounts[lower] == target;
        Console.WriteLine($"found={found}, insertion={lower}");
    }
}
