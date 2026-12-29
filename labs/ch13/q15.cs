using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(string.Join(", ", Views.Newest(new[] { "name", "price", "stock" })));
    }
}

static class Views
{
    public static IEnumerable<string> Newest(string[] values)
    {
        throw new NotImplementedException();
    }
}
