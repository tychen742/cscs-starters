using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] source = { "name", "price" };
        IEnumerable<string> query = source.Where(value => value.Length > 4);
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}
