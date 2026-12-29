using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] workloads =
        { 7, 7, 1 };
        var values = new SortedSet<int>(workloads);
        foreach (int w in values.Reverse().Take(2).Reverse())
        {
            Console.WriteLine(w);
        }
    }
}
