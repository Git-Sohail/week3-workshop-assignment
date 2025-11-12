using System;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Sum from 1 to N (for loop)");
                Console.WriteLine("2. Print numbers 1–20 (while loop)");
                Console.WriteLine("3. Sum of array elements (foreach loop)");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        SumFrom1ToN();
                        break;
                    case 2:
                        PrintNumbersWhileLoop();
                        break;
                    case 3:
                        SumOfArrayElements();
                        break;
                    case 4:
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

            } while (choice != 4);

            Console.ReadLine();
        }

        // Task 1: Sum from 1 to N using for loop
        static void SumFrom1ToN()
        {
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine($"The sum from 1 to {N} is: {sum}");
        }

        // Task 2: Print 1–20 using while loop
        static void PrintNumbersWhileLoop()
        {
            int i = 1;
            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue;
                }

                if (i == 15)
                {
                    break;
                }

                Console.WriteLine(i);
                i++;
            }
        }

        // Task 3: Sum of all elements in an array using foreach
        static void SumOfArrayElements()
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            int sum = 0;

            foreach (int num in numbers)
            {
                sum += num;
            }

            Console.WriteLine($"The sum of all elements in the array is: {sum}");
        }
    }
}
