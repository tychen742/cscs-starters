using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var queue = new WaitingLine();
        var model = new Queue<string>();
        void Compare()
        {
            if (queue.Count != model.Count) { throw new Exception("Wrong count."); }
            if (model.Count > 0 && queue.Peek() != model.Peek()) { throw new Exception("Wrong front."); }
        }
        void Add(string value) { queue.Enqueue(value); model.Enqueue(value); Compare(); }
        void Serve() { if (queue.Dequeue() != model.Dequeue()) { throw new Exception("Wrong service order."); } Compare(); }
        bool rejected = false;
        try { queue.Dequeue(); } catch (InvalidOperationException) { rejected = true; }
        if (!rejected) { throw new Exception("Empty removal accepted."); }
        Add("T-100"); Add("T-100"); Add("T-102");
        rejected = false;
        try { queue.Enqueue("T-999"); } catch (InvalidOperationException) { rejected = true; }
        if (!rejected) { throw new Exception("Overflow accepted."); }
        Compare();
        Serve(); Add("T-103"); Serve(); Add("T-104");
        while (model.Count > 0) { Serve(); }
        Add("T-200"); Serve();
        Console.WriteLine("FIFO, boundary, and reuse checks passed.");
    }
}

class WaitingLine
{
    public int Count { get { return 0; } }
public void Enqueue(string value) { throw new NotImplementedException(); }
public string Dequeue() { throw new NotImplementedException(); }
public string Peek() { throw new NotImplementedException(); }
}
