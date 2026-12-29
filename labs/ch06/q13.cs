using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(IsValid(0) == false ? "PASS" : "FAIL");
        Console.WriteLine(IsValid(1) == true ? "PASS" : "FAIL");
        Console.WriteLine(IsValid(500) == true ? "PASS" : "FAIL");
        Console.WriteLine(IsValid(501) == false ? "PASS" : "FAIL");
    }
    // Your code starts here.
    static bool IsValid(int quantity)
    {
        return false;
    }
    // Your code ends here.
}
