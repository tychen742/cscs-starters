using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] original =
        { 30, 10, 20 };
        int[] copy = original;
        copy[0] = 99;
        Console.WriteLine($"original first={original[0]}, distinct={!ReferenceEquals(original, copy)}");
    }
}
