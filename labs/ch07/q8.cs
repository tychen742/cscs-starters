// Exercise: Compute revenue with a dot product
using System;

class Program
{
    static void Main()
    {
        // Your code ends here.
        double[] prices = { 2.50, 4.00, 3.00 };
        double[] quantities = { 10, 3, 5 };
        Console.WriteLine($"Revenue: {DotProduct(prices, quantities):F2}");
        Console.WriteLine($"Empty: {DotProduct(Array.Empty<double>(), Array.Empty<double>()):F2}");
        try { DotProduct(prices, new double[] { 1, 2 }); }
        catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }

    // Your code starts here.
    static double DotProduct(double[] a, double[] b) { return 0; }
}
