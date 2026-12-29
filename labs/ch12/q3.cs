using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var policy = new ThresholdPolicy();
        foreach (decimal amount in new[] { 49m, 50m, 60m }) { Console.WriteLine(policy.Apply(amount).ToString("F2")); }
        try { policy.Apply(-1m); } catch (ArgumentOutOfRangeException) { Console.WriteLine("Rejected"); }
    }
}

class Policy { public virtual decimal Apply(decimal amount) { return amount; } }
class ThresholdPolicy : Policy
{
    public override decimal Apply(decimal amount)
    {
        throw new NotImplementedException();
    }
}
