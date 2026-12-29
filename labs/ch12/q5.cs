using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Policy policy = new PercentPolicy();
        Console.WriteLine(policy.Apply(60m).ToString("F2"));
    }
}

abstract class Policy { public abstract decimal Apply(decimal subtotal); }
class PercentPolicy : Policy
{
    public override decimal Apply(decimal subtotal)
    {
        throw new NotImplementedException();
    }
}
