using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var keys = new List<int>
        { 1, 5, 9 };
        keys.Clear();
        Console.WriteLine(string.Join(",", keys));
    }
}
