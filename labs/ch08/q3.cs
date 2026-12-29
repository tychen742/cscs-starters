using System;

class Program
{
    static void Main()
    {
        var topics = new System.Collections.Generic.List<string> { "refund", "invoice" };
        bool found = topics.Remove("refund");
        Console.WriteLine($"Found: {found}; count: {topics.Count}");
    }

}
