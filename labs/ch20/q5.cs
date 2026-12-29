using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] degrees =
        { 1, 2, 1, 0 };
        Console.WriteLine($"vertices={degrees.Length}, edges={degrees.Sum()}");
    }
}
