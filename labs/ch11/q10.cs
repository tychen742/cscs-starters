using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine($"amount={new OrderLine(8.50m, 3).Amount:F2}");
    }
}

class OrderLine
{
    public decimal Price { get; }
    public int Quantity { get; }
    public OrderLine(decimal price, int quantity) { Price = price; Quantity = quantity; }
    public decimal Amount
    {
        get
        {
            throw new NotImplementedException();
        }
    }
}
