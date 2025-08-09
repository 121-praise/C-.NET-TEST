using System;

namespace DeveloperTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== .NET C# Developer Test ===\n");

            // Task 1: Variable Declaration and Initialization
            Console.WriteLine("Task 1: Variable Declaration and Initialization");
           

            string name = "John Doe";
            int age = 25;
            bool isAdmin = true;

            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Is Admin: {isAdmin}");
            Console.WriteLine();

            // Task 2: Even or Odd Number Check
            Console.WriteLine("Task 2: Even or Odd Number Check");
        

            Console.Write("Enter an integer: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
            Console.WriteLine();

            // Task 3: Numbers 1 to 10 using for loop
            Console.WriteLine("Task 3: Numbers 1 to 10 using for loop");
            

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // Task 4: Array Operations
            Console.WriteLine("Task 4: Array Operations");
           

            int[] numbers = { 2, 4, 6, 8, 10 };

            // Print the sum of all elements in the array to the console.
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            Console.WriteLine($"Sum of all elements: {sum}");

            //Use a foreach loop to iterate over the array and print each element to the console
            Console.WriteLine("Array elements:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine();

            // Task 5: Method Call
            Console.WriteLine("Task 5: Method Call");
          

            Greet("Alice");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        //  Greet method
        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}