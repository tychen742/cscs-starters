using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(Search.Find(Array.Empty<int>(), 17));
        Console.WriteLine(Search.Find(new[] { 8, 17, 42 }, 1));
        Console.WriteLine(Search.Find(new[] { 8, 17, 42 }, 99));
    }
}

static class Search
{
    public static int Find(int[] values, int target)
    {
        throw new NotImplementedException();
    }
}
