using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var invoices = new[]
        { ("A", 200), ("B", 300), ("C", 200) };
        var key = invoices[2];
        int j = 1;
        while (j >= 0 && invoices[j].Item2 >= key.Item2)
        {
            invoices[j + 1] = invoices[j];
            j--;
        }

        invoices[j + 1] = key;
        Console.WriteLine(string.Join(",", invoices.Select(x => x.Item1)));
    }
}
