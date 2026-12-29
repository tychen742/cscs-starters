using System;

class Program
{
    static void Main()
    {
        int[] arrival = { 120, 85, 230 };
        int[] report = arrival;
        Array.Sort(report);
        Console.WriteLine($"Index: {Array.BinarySearch(report, 120)}");
        Console.WriteLine($"Arrival first: {arrival[0]}");
    }

}
