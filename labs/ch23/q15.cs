using System;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

class Program
{
    static void Main()
    {
        int scanWork = 40;
        int sortWork = 10;
        int queryWork = 18;
        int updates = 3;
        int preparedWork = queryWork;
        Console.WriteLine($"scan={scanWork}, prepared={preparedWork}, choose={(scanWork < preparedWork ? "scan" : "prepared")}");
    }
}
