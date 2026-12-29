using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var policy = new Policy();
        Console.WriteLine(policy.Apply(0m).ToString("F2"));
        Console.WriteLine(policy.Apply(60m).ToString("F2"));
        try { policy.Apply(-1m); } catch (ArgumentOutOfRangeException) { Console.WriteLine("Rejected"); }
    }
}

class Policy
{
    public virtual decimal Apply(decimal subtotal)
    {
        throw new NotImplementedException();
    }
}
