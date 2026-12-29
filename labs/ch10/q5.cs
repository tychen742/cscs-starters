using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var register = new Register();
        register.Cashier = "  Opening  ";
        Console.WriteLine($"Cashier: {register.Cashier}");
    }
}

class Register
{
    private string _cashier = "";
    public string Cashier
    {
        get { return _cashier; }
        set
        {
            _cashier = value; // TODO: remove surrounding spaces.
        }
    }
}
