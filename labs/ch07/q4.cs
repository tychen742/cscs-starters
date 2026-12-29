// Exercise: Read a week of sales
using System;

class Program
{
    static void Main()
    {
        // Your code ends here.
        int[] week = ReadInts("Sales for day", 3);
        PrintSales("Entered:", week);
        PrintSales("None:", ReadInts("Unused", 0));
    }

    // Sample input: 120 | abc | 340 | 95

    static void PrintSales(string label, int[] sales)
    {
        Console.Write(label);
        foreach (int amount in sales) Console.Write(" " + amount);
        Console.WriteLine();
    }

    // Your code starts here.
    static int[] ReadInts(string prompt, int n) { return new int[n]; }
}
