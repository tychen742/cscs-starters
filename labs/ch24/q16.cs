using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        long? remote = 0;
        long? absent = null;
        Console.WriteLine($"Remote reachable={remote > 0}, absent reachable={absent > 0}");
    }
}
