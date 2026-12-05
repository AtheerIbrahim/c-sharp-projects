using System;

namespace Calculator
{
  class Program
  {
    static void Calculator()
        {
            while (true)
            {
               try
            {
                while (true)
                {
                    Console.WriteLine("Choose the operation : \n 1- Addition \n 2- Subtraction \n 3- Multiplication \n 4- Division \n 5- Exit");
                    int choice = Convert.ToInt16(Console.ReadLine());
                    if (choice == 5)
                    {
                        Console.WriteLine("Exiting the calculator. Goodbye!");
                        break;
                    }
                    else if (choice < 1 || choice > 5)
                    {
                        Console.WriteLine("Invalid choice. Please select a valid operation.");
                        continue;
                    }
                
                    Console.Write("Enter first number :");
                    int num1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number :");
                    int num2 = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                    case 1:
                    Console.WriteLine($"Result = {num1 + num2}");
                    break;
                    case 2:
                    Console.WriteLine($"Result = {num1 - num2}");
                    break;
                    case 3:
                    Console.WriteLine($"Result = {num1 * num2}");
                    break;
                    case 4:
                    Console.WriteLine($"Result = {num1 / num2}");
                    break;
                    }
                }
            }
            
            catch (FormatException e)
            {
                Console.WriteLine(e.Message);
            } 
            }
        }
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Calculator App!");
        Calculator();
    }
  }
}