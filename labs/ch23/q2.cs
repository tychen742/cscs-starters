using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var invoices = new[]
        { ("A", 200), ("B", 100), ("C", 200) };
        string id = "none";
        foreach (var invoice in invoices)
        {
            if (invoice.Item2 == 200)
            {
                id = invoice.Item1;
            }
        }

        Console.WriteLine(id);
    }
}
