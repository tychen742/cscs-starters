using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var text = new UndoLog<string>();
        text.Store("name");
        text.Store("price");
        var numbers = new UndoLog<int>();
        numbers.Store(8);
        Console.WriteLine($"text={text.Count}; numbers={numbers.Count}");
    }
}

class UndoLog<T>
{
    private readonly List<T> _items = new List<T>();
    public int Count { get { return _items.Count; } }
    public void Store(T value)
    {
        // TODO: retain the value;
    }
}
