using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Node root = new Node(40);
        Node replacement = null;
        // Your code starts here.
        // TODO: the proposed code forgot to replace root.
        Console.WriteLine($"empty={root == null}");
        // Your code ends here.
    }
}

class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
