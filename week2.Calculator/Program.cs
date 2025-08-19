using System;


namespace week2.Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is a calculator capable of performing basic math operations.");

            while (true)
            {
                
                Console.Write("Please enter the first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Please enter the second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Please enter the operation you want to perform (+, -, *, /): ");
                string operation = Console.ReadLine();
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
                        Console.WriteLine("Error: Division by zero is not allowed.");
                    }
                    else
                    {
                        Console.WriteLine($"The result of {num1} / {num2} is: {num1 / num2}");
                    }
                }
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
