using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] heap =
        { 8, 3, 2, 7, 5 };
        int child = heap[1] > heap[2] ? 1 : 2;
        (heap[0], heap[child]) = (heap[child], heap[0]);
        Console.WriteLine(string.Join(",", heap));
    }
}
