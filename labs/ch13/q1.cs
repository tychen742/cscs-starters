using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        IHistory history = new History();
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

interface IHistory { void Push(string edit); int Count { get; } }
class History : IHistory { private readonly List<string> _items = new List<string>(); public int Count { get { return _items.Count; } } public void Push(string edit) { _items.Add(edit); } }
