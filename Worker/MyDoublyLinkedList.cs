using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmWorker;

public class MyDoublyLinkedList<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;
        public Node? Prev;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? _head;
    private Node? _tail;
    private int _count;

    public int Count => _count;

    // Add to end
    public void AddLast(T value)
    {
        var newNode = new Node(value);

        if (_head == null)
        {
            _head = _tail = newNode;
        }
        else
        {
            newNode.Prev = _tail;
            _tail!.Next = newNode;
            _tail = newNode;
        }

        _count++;
    }

    // Add to beginning
    public void AddFirst(T value)
    {
        var newNode = new Node(value);

        if (_head == null)
        {
            _head = _tail = newNode;
        }
        else
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }

        _count++;
    }

    // Remove first occurrence
    public bool Remove(T value)
    {
        var current = _head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
            {
                // If it's head
                if (current.Prev == null)
                {
                    _head = current.Next;
                    if (_head != null)
                        _head.Prev = null;
                    else
                        _tail = null;
                }
                else
                {
                    current.Prev.Next = current.Next;
                }

                // If it's tail
                if (current.Next == null)
                {
                    _tail = current.Prev;
                }
                else
                {
                    current.Next.Prev = current.Prev;
                }

                _count--;
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public bool Contains(T value)
    {
        var current = _head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
                return true;

            current = current.Next;
        }

        return false;
    }

    // Forward print
    public void PrintForward()
    {
        var current = _head;

        while (current != null)
        {
            Console.Write(current.Value);

            if (current.Next != null)
                Console.Write(" <-> ");

            current = current.Next;
        }

        Console.WriteLine();
    }

    // Backward print (advantage of doubly list)
    public void PrintBackward()
    {
        var current = _tail;

        while (current != null)
        {
            Console.Write(current.Value);

            if (current.Prev != null)
                Console.Write(" <-> ");

            current = current.Prev;
        }

        Console.WriteLine();
    }
}