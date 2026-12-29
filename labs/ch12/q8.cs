using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Policy[] policies = { new IdentityPolicy(), new HalfPolicy() };
        decimal[] amounts = { 0m, 10m, 60m };
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

abstract class Policy { public abstract decimal Apply(decimal amount); }
class IdentityPolicy : Policy { public override decimal Apply(decimal amount) { return amount; } }
class HalfPolicy : Policy { public override decimal Apply(decimal amount) { return amount / 2m; } }
