using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        long before = 0;
        long current = 1;
        for (int i = 2; i <= 5; i++)
        {
            before = current;
            current = before + current;
        }

        Console.WriteLine(current);
    }
}
