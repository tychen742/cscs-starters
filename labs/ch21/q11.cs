using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int remaining = 9;
        for (int steps = 0; steps < 4; steps++)
        {
            Console.WriteLine(remaining);
            remaining = remaining;
        }
    }
}
