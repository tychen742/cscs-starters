using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var head = new Node("WO-10");
        Node tail = head;
        // Your code starts here.
        head = null;
        // TODO: repair the stale tail and print both checks.
        // Your code ends here.
    }
}

class Node { public string Value; public Node(string value) { Value = value; } }
