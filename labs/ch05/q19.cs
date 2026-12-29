using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(BuildLine("DESK-1042", 21));
    }
    // Your code starts here.
    static string BuildLine(string code, int cost)
    {
        Console.WriteLine($"{code}: {cost}");
        return $"{code}: {cost}";
    }
    // Your code ends here.
}
