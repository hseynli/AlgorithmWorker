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
int secondLargest = SecondLargestNumber(new int[] { 3, 5, 7, 2, 8, 1 });
Console.WriteLine(secondLargest);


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