using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var receipts = new[]
        { ("SKU-100001", 4), ("sku-100001", 3) };
        var stock = new Dictionary<string, int>();
        foreach (var receipt in receipts)
        {
            stock[receipt.Item1] = stock.GetValueOrDefault(receipt.Item1) + receipt.Item2;
        }

        Console.WriteLine($"items={stock.Count}, units={stock["SKU-100001"]}");
    }
}
