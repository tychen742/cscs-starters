using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Policy[] policies = { new NoReduction(), new TenPercent(), new FixedReduction() };
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

abstract class Policy { public abstract decimal Apply(decimal amount); }
class NoReduction : Policy { public override decimal Apply(decimal amount) { return amount; } }
class TenPercent : Policy { public override decimal Apply(decimal amount) { return amount * 0.90m; } }
class FixedReduction : Policy { public override decimal Apply(decimal amount) { return amount - 15m; } }
