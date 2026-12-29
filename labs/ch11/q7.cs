using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var original = new Batch("PL-1", 8);
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

record Batch(string Plant, int Units);
