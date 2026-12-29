using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        IDiscountPolicy policy = new TrainingPolicy();
        Console.WriteLine(policy.Apply(3m).ToString("F2"));
        Console.WriteLine(policy.Apply(20m).ToString("F2"));
    }
}

interface IDiscountPolicy { decimal Apply(decimal subtotal); }
class TrainingPolicy : IDiscountPolicy
{
    public decimal Apply(decimal subtotal)
    {
        throw new NotImplementedException();
    }
}
