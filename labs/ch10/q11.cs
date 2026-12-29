using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var front = new Register();
        var annex = new Register();
        // Your code starts here.
        Register.TaxRate = 0.50m;
        // TODO: correct the setting and print both taxes.
        // Your code ends here.
    }
}

class Register { public static decimal TaxRate { get; set; } = 0.50m; public decimal TaxOn(decimal amount) { return amount * TaxRate; } }
