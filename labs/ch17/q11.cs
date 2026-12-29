using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] inorder = { 10, 30, 20, 40 };
        // Your code starts here.
        bool valid = inorder[0] < inorder[^1];
        Console.WriteLine($"strictly ordered={valid}");
        // Your code ends here.
    }
}
