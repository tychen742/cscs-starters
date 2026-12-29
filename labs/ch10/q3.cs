using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var front = new Register();
        var annex = new Register();
        front.RingUp(4.50m, 2);
        annex.RingUp(3.25m, 1);
        Console.WriteLine($"Front: {front.Total:F2}");
        Console.WriteLine($"Annex: {annex.Total:F2}");
    }
}

class Register
{
    public decimal Total { get; private set; }
    public void RingUp(decimal price, int quantity)
    {
        // TODO: update this object;
    }
}
