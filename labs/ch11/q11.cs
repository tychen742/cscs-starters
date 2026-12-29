using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var order = new Order();
        order.Add("SKU-100001", 3);
        try { order.Add("SKU-100002", 0); } catch (ArgumentOutOfRangeException) { Console.WriteLine("Rejected"); }
        Console.WriteLine($"lines={order.Count}");
    }
}

class Order
{
    private readonly List<Line> _lines = new List<Line>();
    public int Count { get { return _lines.Count; } }
    public void Add(string sku, int quantity)
    {
        _lines.Add(new Line(sku, quantity));
if (quantity <= 0) { throw new ArgumentOutOfRangeException(nameof(quantity)); }
    }
}
record Line(string Sku, int Quantity);
