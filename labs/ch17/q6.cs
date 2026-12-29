using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Trees.Preorder(new Node(20, new Node(10), new Node(30)));
    }
}

static class Trees
{
    public static void Preorder(Node node)
    {
        if (node == null) { return; }
Preorder(node.Left);
Console.WriteLine(node.Key);
Preorder(node.Right);
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
