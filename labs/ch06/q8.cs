using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(IsValid(-1));
        Console.WriteLine(IsValid(0));
        Console.WriteLine(IsValid(1));
    }
    // Your code starts here.
    static bool IsValid(int quantity)
    {
        return quantity < 0;
    }
    // Your code ends here.
}
