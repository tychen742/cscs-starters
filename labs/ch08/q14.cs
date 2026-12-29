using System;

class Program
{
    static void Main()
    {
        var demand = new System.Collections.Generic.Dictionary<string, int> { ["refund"] = 2, ["invoice"] = 1 };
        foreach (string key in demand.Keys)
        {
            Console.WriteLine($"{key}: {demand[key]}");
        }
    }

}
