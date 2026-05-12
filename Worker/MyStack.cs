using System;
using System.Collections.Generic;
using System.Text;

namespace AlgorithmWorker;

//LIFO
public class MyStack<T>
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

    private Node? _top;
    private int _count;

    public int Count => _count;

    // Push → O(1)
    public void Push(T value)
    {
        Node newNode = new Node(value);

        newNode.Next = _top;
        _top = newNode;

        _count++;
    }

    // Pop → O(1)
    public T Pop()
    {
        if (_top == null)
            throw new InvalidOperationException("Stack is empty");

        T value = _top.Value;
        _top = _top.Next;

        _count--;
        return value;
    }

    // Peek → O(1)
    public T Peek()
    {
        if (_top == null)
            throw new InvalidOperationException("Stack is empty");

        return _top.Value;
    }

    public bool IsEmpty()
    {
        return _top == null;
    }

    public void Print()
    {
        var current = _top;

        while (current != null)
        {
            Console.WriteLine(current.Value);
            current = current.Next;
        }
    }
}