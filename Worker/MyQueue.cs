using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmWorker;

public class MyQueue<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? _head; // front
    private Node? _tail; // rear
    private int _count;

    public int Count => _count;

    // Enqueue → O(1)
    public void Enqueue(T value)
    {
        Node newNode = new Node(value);

        if (_tail == null)
        {
            _head = _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;
            _tail = newNode;
        }

        _count++;
    }

    // Dequeue → O(1)
    public T Dequeue()
    {
        if (_head == null)
            throw new InvalidOperationException("Queue is empty");

        var value = _head.Value;
        _head = _head.Next;

        if (_head == null)
            _tail = null;

        _count--;
        return value;
    }

    // Peek → O(1)
    public T Peek()
    {
        if (_head == null)
            throw new InvalidOperationException("Queue is empty");

        return _head.Value;
    }

    public bool IsEmpty()
    {
        return _head == null;
    }

    public void Print()
    {
        var current = _head;

        while (current != null)
        {
            Console.Write(current.Value);

            if (current.Next != null)
                Console.Write(" -> ");

            current = current.Next;
        }

        Console.WriteLine();
    }
}