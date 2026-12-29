using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Policy { public string Name { get; } public Policy(string name) { Name = name; } }
class FixedPolicy : Policy { public decimal Reduction { get; } public FixedPolicy(string name, decimal reduction) : base(name) { Reduction = reduction; } }
