using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var waiting = new LinkedList<string>(new[] { "T-102" });
        string restored = "T-101";
        // Your code starts here.
        waiting.AddLast(restored);
        Console.WriteLine(string.Join(", ", waiting));
        // Your code ends here.
    }
}
