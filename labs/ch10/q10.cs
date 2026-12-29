using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var front = new Register();
        var annex = new Register();
        Console.WriteLine(front.Next());
        Console.WriteLine(annex.Next());
        Console.WriteLine(front.Next());
    }
}

class Register
{
    private static int _next = 100;
    public int Next()
    {
        throw new NotImplementedException();
    }
}
