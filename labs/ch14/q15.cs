using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] expected = { "A", "B", "C" };
        string[] observed = { "A", "X", "C" };
        // Your code starts here.
        Console.WriteLine($"same={expected[0] == observed[0] && expected[^1] == observed[^1]}");
        // Your code ends here.
    }
}
