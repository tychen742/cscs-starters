using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int count = 2;
        int[] candidates = { -1, 0, 2, 3 };
        // Your code starts here.
        int valid = 0;
        foreach (int index in candidates) { if (index >= 0 && index < count) { valid++; } }
        Console.WriteLine($"valid insertions={valid}");
        // Your code ends here.
    }
}
