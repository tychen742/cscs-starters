using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"{HalfCharge(5):F2}");
    }
    // Your code starts here.
    static decimal HalfCharge(int units)
    {
        return units / 2;
    }
    // Your code ends here.
}
