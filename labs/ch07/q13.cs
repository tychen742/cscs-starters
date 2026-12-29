// Exercise: Select ascending values and runs
using System;

class Program
{
    static void Main()
    {
        // Your code ends here.
        int[] orders = { 5, 2, 8, 4, 8, 11, 6, 7, 10 };
        int[] runs = { 2, 5, 8, 3, 9, 9, 8 };
        Console.WriteLine("Ascending values:");
        PrintAscendingValues(orders);
        Console.WriteLine("Runs:");
        PrintRuns(runs);
        Console.WriteLine("Empty:");
        PrintAscendingValues(Array.Empty<int>());
        PrintRuns(Array.Empty<int>());
    }

    // Your code starts here.
    static void PrintAscendingValues(int[] a) { }

    static void PrintRuns(int[] a) { }
}
