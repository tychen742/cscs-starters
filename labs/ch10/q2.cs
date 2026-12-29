using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var first = new Register { Name = "Front" };
        var second = first;
        var third = new Register { Name = "Front" };
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Register { public string Name; }
