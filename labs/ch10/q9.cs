using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        decimal front = Pricing.RingUp(9m, 12m, 1);
        decimal annex = Pricing.RingUp(0m, 3.25m, 1);
        Console.WriteLine($"Front: {front:F2}");
        Console.WriteLine($"Annex: {annex:F2}");
    }
}

static class Pricing
{
    public static decimal RingUp(decimal total, decimal price, int quantity)
    {
        throw new NotImplementedException();
    }
}
