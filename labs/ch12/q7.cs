using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Policy policy = new TrainingPolicy();
        Console.WriteLine(policy.Apply(20m).ToString("F2"));
    }
}

class Policy { public virtual decimal Apply(decimal amount) { return amount; } }
class TrainingPolicy : Policy
{
    public new decimal Apply(decimal amount) { return amount - 5m; }
}
