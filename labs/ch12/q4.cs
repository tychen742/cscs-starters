using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Policy policy = new PercentagePolicy();
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Policy { public virtual decimal Apply(decimal amount) { return amount; } }
class PercentagePolicy : Policy { public override decimal Apply(decimal amount) { return amount * 0.8m; } }
