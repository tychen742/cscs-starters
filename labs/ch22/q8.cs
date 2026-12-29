using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] buffer =
        { 9, 10, 20, 30, 99 };
        int[] target =
        { 9, 0, 0, 0, 77 };
        int lo = 1;
        int hi = 4;
        for (int i = lo; i <= hi; i++)
        {
            target[i] = buffer[i];
        }

        Console.WriteLine(string.Join(",", target));
    }
}
