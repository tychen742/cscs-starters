using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var original = new WorkOrder { Quantity = 3 };
        // Your code starts here.
        var copy = original;
        copy.Quantity = 9;
        // TODO: stop sharing the mutable object and print both quantities.
        // Your code ends here.
    }
}

class WorkOrder { public int Quantity { get; set; } }
