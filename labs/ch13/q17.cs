using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        Console.WriteLine(string.Join(", ", Views.Prices(new[] { "name", "price checked", "stock", "price revised" })));
        Console.WriteLine($"empty={Views.Prices(Array.Empty<string>()).Count()}");
    }
}

static class Views
{
    public static IEnumerable<string> Prices(string[] values)
    {
        throw new NotImplementedException();
    }
}
