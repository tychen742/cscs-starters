using System;

class Program
{
    static void Main()
    {
        decimal amount = 100m;
        decimal discount = 10m;
        decimal taxRate = 0.07m;
        decimal total = amount - discount + amount * taxRate;
        Console.WriteLine($"{total:F2}");
    }

}
