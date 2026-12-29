using System;

class Program
{
    static void Main()
    {
        int[] original = { 120, 85 };
        int[] report = original;
        report[0] = 999;
        Console.WriteLine($"Original: {original[0]}; report: {report[0]}");
    }

}
