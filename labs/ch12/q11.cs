using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var policy = new RecordingPolicy();
        var checkout = new Checkout(policy);
        decimal quote = checkout.Quote(60m);
        Console.WriteLine($"quote={quote:F2}; calls={policy.Calls}; argument={policy.LastSubtotal:F2}");
    }
}

interface IDiscountPolicy { decimal Apply(decimal subtotal); }
class RecordingPolicy : IDiscountPolicy
{
    public int Calls { get; private set; }
    public decimal LastSubtotal { get; private set; }
    public decimal Apply(decimal subtotal) { throw new NotImplementedException(); }
}
class Checkout
{
    public Checkout(IDiscountPolicy policy) { }
    public decimal Quote(decimal subtotal) { throw new NotImplementedException(); }
}
