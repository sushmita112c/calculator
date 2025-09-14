using System;

namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            Console.WriteLine("Basic Calculator");

            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operation (+, -, *, /): ");
            string op = Console.ReadLine();

            try
            {
                double result = 0;

                switch (op)
                {
                    case "+":
                        result = calc.Add(num1, num2);
                        break;
                    case "-":
                        result = calc.Subtract(num1, num2);
                        break;
                    case "*":
                        result = calc.Multiply(num1, num2);
                        break;
                    case "/":
                        result = calc.Divide(num1, num2);
                        break;
                    default:
                        Console.WriteLine("Invalid operation");
                        return;
                }

                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

         }
    }
}
