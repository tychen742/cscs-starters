// Exercise: Normalize a job code
// exercise-id: cscs-methods-connected-lab-1
using System;

class Program
{
    static void Main()
    {
        string raw = "  HeLp-1042  ";
        Console.WriteLine("Code: [" + NormalizeCode(raw) + "]");
        Console.WriteLine("Raw: [" + raw + "]");
        Console.WriteLine("Empty: [" + NormalizeCode("") + "]");
        Console.WriteLine("Clean: [" + NormalizeCode("DESK-0007") + "]");
        Console.WriteLine("Alias: [" + NormalizeCode("hElP-0007") + "]");
    }

    // Your code starts here.
    static string NormalizeCode(string raw) { return raw; }
}
