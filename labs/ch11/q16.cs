using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var order = new Order();
        order.Add(3);
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Order { private readonly List<int> _units = new List<int>(); public int Count { get { return _units.Count; } } public void Add(int units) { if (units <= 0) { throw new ArgumentOutOfRangeException(nameof(units)); } _units.Add(units); } }
