using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(new Checkout(new FixedPolicy()).Quote(60m).ToString("F2"));
    }
}

interface IDiscountPolicy { decimal Apply(decimal subtotal); }
class FixedPolicy : IDiscountPolicy { public decimal Apply(decimal subtotal) { return subtotal - 15m; } }
class Checkout
{
    private readonly IDiscountPolicy _policy;
    public Checkout(IDiscountPolicy policy) { _policy = policy; }
    public decimal Quote(decimal subtotal)
    {
        throw new NotImplementedException();
    }
}
