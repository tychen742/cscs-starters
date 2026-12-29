using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] invoices =
        { 8, -3 };
        int target = 5;
        bool rejected = invoices[0] > target;
        int sum = rejected ? invoices[0] : invoices.Sum();
        Console.WriteLine($"feasible={!rejected && sum == target}, total={sum}");
    }
}
