using System;

class Program
{
    static void Main()
    {
        decimal actual = Candidate(100);
        Console.WriteLine($"Expected: 90.00; actual: {actual:F2}");
        // Your code starts here.
        // TODO: print whether actual equals 90m.
        // Your code ends here.
    }
    static decimal Candidate(int units)
    {
        return units > 100 ? units * 0.90m : units;
    }
}
