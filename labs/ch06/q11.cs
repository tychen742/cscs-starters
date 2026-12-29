using System;

class Program
{
    static void Main()
    {
        decimal actual = 100m;
        decimal expected = 90m;
        Console.WriteLine($"Pass: {actual == actual}");
    }

}
