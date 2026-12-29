using System;

class Program
{
    static void Main()
    {
        int[] downtown = { 1200, 950, 1100, 1300, 1650, 2100, 1800 };
        int[] airport = { 800, 870, 900, 950, 1020, 1100, 1250 };
        int target = 1000;

        Console.WriteLine($"Downtown days at or above {target}: {CountAtLeast(downtown, target)}");
        Console.WriteLine($"Airport days at or above {target}: {CountAtLeast(airport, target)}");
        Console.WriteLine($"Downtown grew every day: {IsAscending(downtown)}");
        Console.WriteLine($"Airport grew every day: {IsAscending(airport)}");
    }

    // Return how many values in sales are at least target.
    static int CountAtLeast(int[] sales, int target)
    {
        // Your code starts here.

        return 0; // replace this line

        // Your code ends here.
    }

    // Return true if each value is at least as large as the one before it.
    // An array with fewer than two values counts as ascending.
    static bool IsAscending(int[] sales)
    {
        // Your code starts here.

        return false; // replace this line

        // Your code ends here.
    }
}
