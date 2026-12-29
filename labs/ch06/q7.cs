using System;

class Program
{
    static void Main()
    {
        Check(99, 420.75m);
        Check(100, 382.50m);
        Check(102, 390.15m);
    }

    static decimal LineTotal(int quantity)
    {
        decimal total = quantity * 4.25m;
        // Your code starts here.
        if (quantity > 100) // TODO: the clerk's report points at this condition
        // Your code ends here.
            total -= total * 0.10m;
        return total;
    }

    static void Check(int quantity, decimal expected)
    {
        decimal actual = LineTotal(quantity);
        Console.WriteLine($"{(actual == expected ? "PASS" : "FAIL")} {quantity} units: expected {expected:F2}, actual {actual:F2}");
    }
}
