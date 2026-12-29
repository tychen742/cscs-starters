using System;

class Program
{
    static void Main()
    {
        int units = 14;
        int capacity = 4;
        double quotient = (double)(units / capacity);
        Console.WriteLine($"{quotient:F2}");
    }

}
