using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] items = { "WO-10", "WO-20", null, null };
        int count = 2;
        // Your code starts here.
        if (count < items.Length) { Array.Resize(ref items, items.Length * 2); }
        // TODO: repair the condition, append, and report.
        // Your code ends here.
    }
}
