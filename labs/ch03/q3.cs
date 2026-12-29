using System;

class Program
{
    static void Main()
    {
        int age = 17;
        bool trained = true;
        Console.WriteLine($"Eligible: {age >= 18 || trained}");
    }

}
