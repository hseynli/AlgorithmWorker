namespace AlgorithmWorker
{
    public class MyLinkedList<T>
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

        private Node? _head;
        private Node? _tail;
        private int _count;

        public int Count => _count;

        public void AddLast(T value)
        {
            Node newNode = new Node(value);

            if (_head == null)
            {
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                _tail!.Next = newNode;
                _tail = newNode;
            }

            _count++;
        }

        public void AddFirst(T value)
        {
            Node newNode = new Node(value);

            newNode.Next = _head;
            _head = newNode;

            if (_tail == null)
                _tail = newNode;

            _count++;
        }

        public bool Remove(T value)
        {
            if (_head == null)
                return false;

            if (EqualityComparer<T>.Default.Equals(_head.Value, value))
            {
                _head = _head.Next;

                if (_head == null)
                    _tail = null;

                _count--;
                return true;
            }

            Node current = _head;

            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Next.Value, value))
                {
                    current.Next = current.Next.Next;

                    if (current.Next == null)
                        _tail = current;

                    _count--;
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        public bool Contains(T value)
        {
            Node? current = _head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                    return true;

                current = current.Next;
            }

            return false;
        }

        public void Print()
        {
            Node? current = _head;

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
}
