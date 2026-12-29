using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        Console.WriteLine($"empty={Trees.Height(null)}; leaf={Trees.Height(new Node(10))}; chain={Trees.Height(new Node(10, null, new Node(20, null, new Node(30))))}");
    }
}

static class Trees
{
    public static int Height(Node node)
    {
        if (node == null) { return 0; }
return 1 + Math.Max(Height(node.Left), Height(node.Right));
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
