using System;


namespace week2.Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Tell the user what the program does
            Console.WriteLine("This is a calculator capable of performing basic math operations.");

            while (true)
            {
                //Prompt the user to enter two numbers and an operation
                Console.Write("Please enter the first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Please enter the second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Please enter the operation you want to perform (+, -, *, /): ");
                string operation = Console.ReadLine();
                //Perform the calculation based on the operation entered
                if (operation == "+")
                {
                    Console.WriteLine($"The result of {num1} + {num2} is: {num1 + num2}");
                }
                else if (operation == "-")
                {
                    Console.WriteLine($"The result of {num1} - {num2} is: {num1 - num2}");
                }
                else if (operation == "*")
                {
                    Console.WriteLine($"The result of {num1} * {num2} is: {num1 * num2}");
                }
                else if (operation == "/")
                {
                    if (num2 == 0)
                    {
                        //incase of division by zero
                        Console.WriteLine("Error: Division by zero is not allowed.");
                    }
                    else
                    {
                        Console.WriteLine($"The result of {num1} / {num2} is: {num1 / num2}");
                    }
                }
                //Ask the user if they want to perform another calculation
                Console.WriteLine("Do you want to perform another calculation? (yes/no)");
                string response = Console.ReadLine();
                if (response.ToLower() != "yes")
                {
                    break;
                }
            }

        }
    }
}
