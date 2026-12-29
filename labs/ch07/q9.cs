using System;

class Program
{
    static void Main()
    {
        int[] downtown = { 1200, 950, 1100, 1300, 1650, 2100, 1800 };
        int[] airport = { 800, 870, 900, 950, 1020, 1100, 1250 };

        int[] combined = CombineSales(downtown, airport);

        PrintSales("Downtown:", downtown);
        PrintSales("Airport:", airport);
        PrintSales("Combined:", combined);
        Console.WriteLine($"Downtown still starts with: {downtown[0]}");
    }

    // Return a NEW array where each element is the sum of the matching
    // elements of a and b. Assume a and b have the same Length.
    static int[] CombineSales(int[] a, int[] b)
    {
        // Your code starts here.

        return new int[a.Length]; // replace this line

        // Your code ends here.
    }

    static void PrintSales(string label, int[] sales)
    {
        Console.Write(label);
        foreach (int amount in sales)
        {
            Console.Write(" " + amount);
        }
        Console.WriteLine();
    }
}
