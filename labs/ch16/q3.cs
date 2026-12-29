using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] arrivals = { 8, 17, 42, 17 };
        // Your code starts here.
        int found = -1;
        for (int i = 0; i < arrivals.Length; i++) { if (arrivals[i] == 17) { found = i; } }
        Console.WriteLine(found);
        // Your code ends here.
    }
}
