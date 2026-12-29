using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine($"leaf removed={Trees.RemoveLocated(new Node(10)) == null}");
        Console.WriteLine($"survivor={Trees.RemoveLocated(new Node(20, null, new Node(30))).Key}");
    }
}

static class Trees
{
    public static Node RemoveLocated(Node node)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
