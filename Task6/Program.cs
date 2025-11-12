using System;

namespace       Task6
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Convert input to integer");
                Console.WriteLine("2. Password length validation");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        ConvertInputToInteger();
                        break;
                    case 2:
                        PasswordValidation();
                        break;
                    case 3:
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

            } while (choice != 3);

            Console.ReadLine();
        }

        // Task 1: Convert user input to integer
        static void ConvertInputToInteger()
        {
            try
            {
                Console.Write("Enter a number: ");
                string input = Console.ReadLine();

                int number = Convert.ToInt32(input);
                Console.WriteLine($"You entered: {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed: Converted to interger Successfully.");
            }
        }

        // Task 2: Password validation using throw
        static void PasswordValidation()
        {
            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (password.Length < 6)
                {
                    throw new Exception("Password must be at least 6 characters.");
                }

                Console.WriteLine("Password satisfied the requirement.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}