using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine(new Register("Front").Name);
        Console.WriteLine(new Register("Annex").Name);
    }
}

class Register
{
    public string Name { get; }
    public Register(string name)
    {
        // TODO: assign Name;
    }
}
