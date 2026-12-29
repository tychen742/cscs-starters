using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var head = new Node("CUT", new Node("PACK"));
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Node { public string Value; public Node Next; public Node(string value, Node next = null) { Value = value; Next = next; } }
