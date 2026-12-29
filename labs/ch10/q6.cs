using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var register = new Register();
        foreach (string value in new string[] { "  ", "", null })
        {
            try { register.Cashier = value; } catch (ArgumentException) { Console.WriteLine("Rejected"); }
        }
        Console.WriteLine(register.Cashier);
    }
}

class Register
{
    private string _cashier = "Opening";
    public string Cashier
    {
        get { return _cashier; }
        set
        {
            _cashier = value.Trim(); // TODO: validate before mutation.
        }
    }
}
