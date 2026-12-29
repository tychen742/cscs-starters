using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int[] adjustments =
        { -400, -100, -300 };
        int maximum = 0;
        foreach (int value in adjustments)
        {
            if (value > maximum)
            {
                maximum = value;
            }
        }

        Console.WriteLine($"maximum={maximum}");
    }
}
