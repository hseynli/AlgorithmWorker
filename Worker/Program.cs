string[] cities = { "Rome", "Paris", "Tokyo", "Lima" };
var students = new[] { "Carlos-B", "Alice-A", "Bob-B", "Diana-A" };

// Sort by grade letter only (the character after the dash)
var byGrade = students.OrderBy(s => s.Split('-')[1]).ToArray();

//*****Binary search
//int[] array = Enumerable.Range(1, 500).ToArray();
//int target = 200;
//BinarySearch(array, target);

//*****MoveZeroes
//MoveZeroes(new int[] { 0, 1, 0, 3, 12 });

//*****SecondLargestNumber
//int secondLargest = SecondLargestNumber([3, 5, 7, 2, 8, 1]);
//Console.WriteLine(secondLargest);

//*****MyLinkedList
//MyLinkedList<int> list = new MyLinkedList<int>();
//list.AddLast(10);
//list.AddLast(20);
//list.AddLast(30);

//list.AddFirst(5);

//list.Print();

//*****MyDoublyLinkedList
//var list = new MyDoublyLinkedList<int>();

//list.AddLast(10);
//list.AddLast(20);
//list.AddLast(30);

//list.AddFirst(5);

//list.PrintForward();

//list.PrintBackward();
//// 30 <-> 20 <-> 10 <-> 5

//Console.WriteLine(list.Contains(20));
//list.Remove(20);
//list.PrintForward();
//// 5 <-> 10 <-> 30
//Console.WriteLine(list.Count);

//*****MyStack (LIFO)
//var stack = new MyStack<int>();

//stack.Push(10);
//stack.Push(20);
//stack.Push(30);

//stack.Print();
//// 30, 20, 10

//Console.WriteLine(stack.Peek());
//// 30

//Console.WriteLine(stack.Pop());
//// 30

//Console.WriteLine(stack.Pop());
//// 20

//Console.WriteLine(stack.Count);

//*****MyQueue (FIFO)
//MyQueue<int> queue = new MyQueue<int>();

//queue.Enqueue(10);
//queue.Enqueue(20);
//queue.Enqueue(30);

//queue.Print();
//// 10 -> 20 -> 30

//Console.WriteLine(queue.Peek());
//// 10

//Console.WriteLine(queue.Dequeue());
//// 10

//queue.Print();
// 20 -> 30

//Console.WriteLine(queue.Count);

//*****Password Validator
//Solution.ValidatePassword("Password123", new string[] { "length", "upper", "digit" });

//*****Strategy and Builder Pattern for Pricing Calculation
//Console.WriteLine(AlgorithmWorker.StrategyAndBuilder.Solution.CalculatePrice("regular", 10m, 5, 0));    // 50
//Console.WriteLine(AlgorithmWorker.StrategyAndBuilder.Solution.CalculatePrice("bulk", 10m, 20, 0));      // 180 (10% off)
//Console.WriteLine(AlgorithmWorker.StrategyAndBuilder.Solution.CalculatePrice("bulk", 10m, 60, 0));      // 480 (20% off)
//Console.WriteLine(AlgorithmWorker.StrategyAndBuilder.Solution.CalculatePrice("seasonal", 10m, 10, 15)); // 85

string[] processors = { "trim", "removepunctuation", "compress" };
string input = "   Hello,   world!!!   ";

Console.WriteLine(AlgorithmWorker.ExtensibleProcessors.Solution.ProcessText(processors, input));

Console.WriteLine("\nDone!");

static void BinarySearch(int[] array, int target)
{
    int left = 0;
    int right = array.Length - 1;
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (array[mid] == target)
        {
            Console.WriteLine($"Found:{array[mid]}"); // found
            return;
        }
        else if (array[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }
    Console.WriteLine("Not found");
}

static int[] MoveZeroes(int[] array)
{
    int write = 0;

    // Step 1: Move all non-zero elements forward
    for (int read = 0; read < array.Length; read++)
    {
        if (array[read] != 0)
        {
            array[write] = array[read];
            write++;
        }
    }

    // Step 2: Fill the rest with zeroes
    while (write < array.Length)
    {
        array[write] = 0;
        write++;
    }

    return array;
}

static int SecondLargestNumber(int[] array)
{
    if (array.Length < 2)
        throw new ArgumentException("Array must contain at least two elements.");

    int largest = int.MinValue;
    int secondLargest = int.MinValue;

    foreach (int number in array)
    {
        if (number > largest)
        {
            secondLargest = largest;
            largest = number;
        }
        else if (number > secondLargest && number != largest)
        {
            secondLargest = number;
        }
    }
    if (secondLargest == int.MinValue)
    {
        throw new InvalidOperationException("No second largest number found.");
    }
    return secondLargest;
}