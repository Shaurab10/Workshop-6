using System;

class Program
{
    // Task 3 method
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
            {
                Console.WriteLine(n);
            }
        }
    }

    static void Main(string[] args)
    {
        int[] nums = { 1, 2, 3, 4, 5, 10, 12, 15, 20 };

        Console.WriteLine("Only even numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);      // even numbers

        Console.WriteLine("Only numbers greater than 10:");
        ProcessNumbers(nums, n => n > 10);          // > 10
    }
}
