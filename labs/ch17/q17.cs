using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {

        var index = new Index();
        var model = new SortedSet<int>();
        void Check()
        {
            if (index.Count != model.Count || !index.Snapshot().SequenceEqual(model) || !index.IsValid()) { throw new Exception("Tree contract broken."); }
        }
        void Add(int key) { if (index.Add(key) != model.Add(key)) { throw new Exception("Wrong add result."); } Check(); }
        void Close(int key) { if (index.Remove(key) != model.Remove(key)) { throw new Exception("Wrong remove result."); } Check(); }
        Close(999);
        foreach (int key in new[] { 40, 20, 60, 10, 30, 50, 70, 55 }) { Add(key); }
        Add(40); Close(999); Close(10); Close(20); Close(40);
        if (!index.Snapshot().Contains(55)) { throw new Exception("Successor child lost."); }
        foreach (int key in model.ToArray()) { Close(key); }
        Add(7); Close(7); Add(int.MinValue); Add(int.MaxValue); Close(int.MinValue); Close(int.MaxValue);
        Console.WriteLine("Ordering, membership, root removal, and reuse checks passed.");
    }
}

class Index
{
    public int Count { get { return 0; } }
public bool Add(int key) { throw new NotImplementedException(); }
public bool Remove(int key) { throw new NotImplementedException(); }
public int[] Snapshot() { throw new NotImplementedException(); }
public bool IsValid() { throw new NotImplementedException(); }
}
class Node { public int Key; public Node Left; public Node Right; public Node(int key, Node left = null, Node right = null) { Key = key; Left = left; Right = right; } }
