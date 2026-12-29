using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var left = (Id: "A", Amount: 20);
        var right = (Id: "C", Amount: 20);
        Console.WriteLine(left.Amount < right.Amount ? left.Id : right.Id);
    }
}
