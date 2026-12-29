using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        var source = new List<Line> { new Line("SKU-100001", 3) };
        var order = new Order(source);
        source.Clear();
        Line[] snapshot = order.Snapshot();
        snapshot[0] = new Line("changed", 99);
        Console.WriteLine($"source={source.Count}; owned={order.Snapshot().Length}; units={order.Snapshot()[0].Quantity}");
        bool nullList = false;
        bool nullLine = false;
        try { new Order(null); } catch (ArgumentNullException) { nullList = true; }
        try { new Order(new List<Line> { null }); } catch (ArgumentException) { nullLine = true; }
        Console.WriteLine($"null list={nullList}; null line={nullLine}; empty={new Order(new List<Line>()).Snapshot().Length}");
    }
}

class Order
{
    private readonly List<Line> _lines;
    public Order(List<Line> lines)
    {
        throw new NotImplementedException();
    }
    public Line[] Snapshot() { return _lines.ToArray(); }
}
record Line(string Sku, int Quantity);
