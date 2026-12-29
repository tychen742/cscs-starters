using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Line[] original = { new Line("SKU-100001", 3) };
        Line[] snapshot = { new Line("SKU-100001", 3) };
        // Your code starts here.
        Console.WriteLine(ReferenceEquals(original, original));
        // TODO: compare the intended objects.
        // Your code ends here.
    }
}

record Line(string Sku, int Quantity);
