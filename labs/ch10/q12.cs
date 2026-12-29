using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(new Register("Front", 21m));
        Console.WriteLine(new Register("Annex", 3.25m));
    }
}

class Register
{
    public string Name { get; }
    public decimal Total { get; }
    public Register(string name, decimal total) { Name = name; Total = total; }
    public override string ToString()
    {
        throw new NotImplementedException();
    }
}
