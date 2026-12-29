using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] sizes =
        { 1, 5, 8 };
        foreach (int n in sizes)
        {
            int left = n / 2;
            int right = n / 2;
            Console.WriteLine($"{n}: {left}+{right}={left + right}");
        }
    }
}
