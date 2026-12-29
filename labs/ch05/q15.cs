using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"[{Clean("  desk-0007  ")}]");
    }
    // Your code starts here.
    static string Clean(string raw)
    {
        raw.Trim();
        return raw.ToUpperInvariant();
    }
    // Your code ends here.
}
