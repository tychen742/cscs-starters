using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] heap =
        { 1, 4, 2, 3 };
        int violations = 0;
        for (int child = 1; child < Math.Min(3, heap.Length); child++)
        {
            if (heap[0] > heap[child])
            {
                violations++;
            }
        }

        Console.WriteLine($"violations={violations}");
    }
}
