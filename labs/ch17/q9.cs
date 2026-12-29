using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Node root = null;
        root = Trees.Insert(root, 40);
        root = Trees.Insert(root, 20);
        root = Trees.Insert(root, 60);
        Node original = root;
        root = Trees.Insert(root, 40);
        Console.WriteLine($"root={root.Key}; left={root.Left.Key}; right={root.Right.Key}; duplicate kept={ReferenceEquals(original, root)}");
    }
}

static class Trees
{
    public static Node Insert(Node node, int key)
    {
        throw new NotImplementedException();
    }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
