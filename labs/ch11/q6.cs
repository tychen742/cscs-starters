using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var first = new Batch("PL-1", 8);
        var same = new Batch("PL-1", 8);
        var different = new Batch("PL-1", 9);
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

record Batch(string Plant, int Units);
