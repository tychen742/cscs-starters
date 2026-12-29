using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Line[] lines = { new Line("SKU-100001", 2), new Line("SKU-100002", 4), new Line("SKU-100001", 3) };
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

record Line(string Sku, int Quantity);
