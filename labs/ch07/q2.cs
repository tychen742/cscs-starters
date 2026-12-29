using System;

class Program
{
    static void Main()
    {
        string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        int[] downtown = { 1200, 950, 1100, 1300, 1650, 2100, 1800 };

        int total = Total(downtown);
        double average = (double)total / downtown.Length;
        int low = LowestDay(downtown);

        Console.WriteLine($"Weekly total: {total}");
        Console.WriteLine($"Daily average: {average:F2}");
        Console.WriteLine($"Lowest day: {days[low]} ({downtown[low]})");
    }

    // Return the sum of all values in sales.
    static int Total(int[] sales)
    {
        // Your code starts here.

        return 0; // replace this line

        // Your code ends here.
    }

    // Return the index of the smallest value in sales.
    // Assume sales contains at least one value.
    static int LowestDay(int[] sales)
    {
        // Your code starts here.

        return 0; // replace this line

        // Your code ends here.
    }
}
