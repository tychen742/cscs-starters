using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var log = new UndoLog<int>(new[] { 8 });
        Console.WriteLine($"{log.TryUndo(out int value)}:{value}");
        Console.WriteLine($"{log.TryUndo(out value)}:{value}");
    }
}

class UndoLog<T>
{
    private readonly List<T> _items;
    public UndoLog(T[] values) { _items = new List<T>(values); }
    public bool TryUndo(out T value)
    {
        throw new NotImplementedException();
    }
}
