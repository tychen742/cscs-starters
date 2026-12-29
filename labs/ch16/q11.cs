using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] original = { 17, 8, 17, 42 };
        int[] candidate = { 8, 17, 42, 42 };
        // Your code starts here.
        bool preserved = candidate.SequenceEqual(candidate.OrderBy(x => x));
        Console.WriteLine($"occurrences preserved={preserved}");
        // Your code ends here.
    }
}
