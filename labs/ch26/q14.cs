using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        long preparation = 9;
        long[] scans =
        { 40, 60, 80 };
        Console.WriteLine($"total={preparation * scans.Length + scans.Sum()}");
    }
}
