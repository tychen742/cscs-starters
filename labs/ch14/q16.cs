using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        WorkOrderArray<string> array = new WorkOrderArray<string>();
        WorkOrderChain<string> chain = new WorkOrderChain<string>();
        Apply(array, chain);
        string[] expected = { "URGENT", "WO-10", "WO-30" };
        if (array.Count != 3 || chain.Count != 3 ||
            !expected.SequenceEqual(array) || !expected.SequenceEqual(chain))
        {
            throw new Exception("Sequence broken.");
        }

        int reads = 100;
        int count = 9;
        int arrayReads = reads;
        int advances = reads * (count - 1);
        Console.WriteLine($"array reads={arrayReads}; linked advances={advances}");
        Console.WriteLine(arrayReads < advances
            ? "Choose array for these reads."
            : "Choose linked nodes for these reads.");
    }

    static void Apply(WorkOrderArray<string> array, WorkOrderChain<string> chain)
    {
        // Your code starts here.
        // Your code ends here.
    }
}

public class WorkOrderArray<T> : IEnumerable<T>
{
    private T[] _items = new T[2];
    public int Count { get; private set; }
    public int Capacity => _items.Length;

    public T this[int index]
    {
        get
        {
            CheckElement(index);
            return _items[index];
        }
    }

    private void CheckElement(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    private void EnsureRoom()
    {
        if (Count < Capacity)
        {
            return;
        }

        var larger = new T[Capacity * 2];
        Array.Copy(_items, larger, Count);
        _items = larger;
    }

    public void Add(T value) => Insert(Count, value);
    public void Insert(int index, T value)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        EnsureRoom();
        for (int i = Count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[index] = value;
        Count++;
    }

    public T RemoveAt(int index)
    {
        CheckElement(index);
        T removed = _items[index];
        for (int i = index; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        Count--;
        _items[Count] = default!;
        return removed;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public class WorkOrderChain<T> : IEnumerable<T>
{
    private sealed class Node
    {
        public T Value;
        public Node? Next;
        public Node(T value, Node? next = null)
        {
            Value = value;
            Next = next;
        }
    }

    private Node? _head;
    private Node? _tail;
    public int Count { get; private set; }

    public T this[int index] => NodeAt(index).Value;
    private Node NodeAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        Node? current = _head;
        for (int i = 0; i < index && current is not null; i++)
        {
            current = current.Next;
        }

        if (current is null)
        {
            throw new InvalidOperationException("Count does not match the links.");
        }

        return current;
    }

    public void Add(T value)
    {
        var added = new Node(value);
        if (_tail is null)
        {
            _head = added;
        }
        else
        {
            _tail.Next = added;
        }

        _tail = added;
        Count++;
    }

    public void Insert(int index, T value)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (index == Count)
        {
            Add(value);
            return;
        }

        if (index == 0)
        {
            _head = new Node(value, _head);
        }
        else
        {
            Node previous = NodeAt(index - 1);
            previous.Next = new Node(value, previous.Next);
        }

        Count++;
    }

    public T RemoveAt(int index)
    {
        // validates index
        Node removed = NodeAt(index);
        if (index == 0)
        {
            _head = removed.Next;
            if (_head is null)
            {
                _tail = null;
            }
        }
        else
        {
            Node previous = NodeAt(index - 1);
            previous.Next = removed.Next;
            if (ReferenceEquals(removed, _tail))
            {
                _tail = previous;
            }
        }

        Count--;
        return removed.Value;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (Node? current = _head; current is not null; current = current.Next)
        {
            yield return current.Value;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
