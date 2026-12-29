using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        var root = new Node(40, new Node(20, new Node(10), new Node(30)), new Node(60));
        Console.WriteLine($"empty={Trees.Count(null)}; nodes={Trees.Count(root)}");
    }
}

static class Trees
{
    public static int Count(Node node)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
