using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var stock = new Dictionary<string, int>
        { ["SKU-100001"] = 4 };
        foreach (string id in new[]
        { "SKU-100001", "SKU-999999" }

        )
        {
            Console.WriteLine($"{id}: {stock[id]}");
        }

        Console.WriteLine($"count={stock.Count}");
    }
}
