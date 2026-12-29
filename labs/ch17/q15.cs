using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var root = new Node(40, new Node(20), new Node(60, new Node(50, null, new Node(55)), new Node(70)));
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
