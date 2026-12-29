using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine($"matching={Trees.CountAtLeast(new Node(40, new Node(10), new Node(30, new Node(20))), 20)}");
    }
}

static class Trees
{
    public static int CountAtLeast(Node node, int minimum)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
