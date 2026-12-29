using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var expected = new HashSet<string>
        { "SKU-100001", "SKU-100002" };
        var actual = new HashSet<string>
        { "SKU-100001" };
        expected.ExceptWith(actual);
        Console.WriteLine($"missing={string.Join(",", expected.OrderBy(x => x))}; expected count={expected.Count}");
    }
}
