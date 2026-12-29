using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        var bucket = new[]
        { (1, "Notebook"), (9, "Pen") };
        foreach (int wanted in new[]
        { 9, 13 }

        )
        {
            Console.WriteLine($"{wanted}: {bucket[0].Item2}");
        }
    }
}
