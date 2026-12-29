using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var log = new UndoLog<int>(new[] { 3, 8 });
        int[] snapshot = log.Snapshot();
        snapshot[0] = 99;
        Console.WriteLine($"snapshot={snapshot[0]}; stored={log.Snapshot()[0]}");
    }
}

class UndoLog<T>
{
    private readonly List<T> _items;
    public UndoLog(T[] values) { _items = new List<T>(values); }
    public T[] Snapshot()
    {
        throw new NotImplementedException();
    }
}
