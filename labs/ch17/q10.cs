using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        var root = new Node(40, new Node(20, new Node(10), new Node(30)), new Node(60));
        Console.WriteLine($"find 30={Trees.Contains(root, 30)}");
        Console.WriteLine($"find 35={Trees.Contains(root, 35)}");
    }
}

static class Trees
{
    public static bool Contains(Node node, int key)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
