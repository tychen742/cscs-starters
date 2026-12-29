using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(string.Join(", ", Views.Arrivals(new[] { "name", "price", "stock" })));
    }
}

static class Views
{
    public static IEnumerable<string> Arrivals(string[] values)
    {
        throw new NotImplementedException();
    }
}
