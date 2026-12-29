using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Console.WriteLine($"sum={Trees.Sum(new Node(20, new Node(10), new Node(30)))}; empty={Trees.Sum(null)}");
    }
}

static class Trees
{
    public static long Sum(Node node)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
