using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] batch =
        { 40, -5, 20 };
        long Sum(int start) => start >= batch.Length - 1 ? 0 : batch[start] + Sum(start + 1);
        Console.WriteLine($"sum={Sum(0)}, empty={Sum(batch.Length)}");
    }
}
