// Calculator.cs
// A menu-driven Scientific Calculator (console UI) in C#
// Compile & run with the .NET SDK:
//    dotnet run --project .   (if placed in a console project)
// or:
//    csc Calculator.cs && Calculator.exe

using System;

namespace ScientificCalculator
{
    class Program
    {
        static double ReadNumber(string prompt)
        {
            double value;
            Console.Write(prompt);
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("  Invalid input, please enter a number: ");
            }
            return value;
        }

        static long Factorial(int n)
        {
            if (n < 0) return 0;
            long result = 1;
            for (int i = 2; i <= n; i++) result *= i;
            return result;
        }

        static void PrintHeader()
        {
            Console.WriteLine();
            Console.WriteLine("==============================================");
            Console.WriteLine("           SCIENTIFIC CALCULATOR (C#)");
            Console.WriteLine("==============================================");
            Console.WriteLine(" 1  Add            (a + b)");
            Console.WriteLine(" 2  Subtract       (a - b)");
            Console.WriteLine(" 3  Multiply       (a * b)");
            Console.WriteLine(" 4  Divide         (a / b)");
            Console.WriteLine(" 5  Power           (a ^ b)");
            Console.WriteLine(" 6  Square Root     sqrt(a)");
            Console.WriteLine(" 7  Sine            sin(a) [degrees]");
            Console.WriteLine(" 8  Cosine          cos(a) [degrees]");
            Console.WriteLine(" 9  Tangent         tan(a) [degrees]");
            Console.WriteLine("10  Natural Log     ln(a)");
            Console.WriteLine("11  Log base 10     log10(a)");
            Console.WriteLine("12  Factorial       n!");
            Console.WriteLine("13  Exponential     e^a");
            Console.WriteLine("14  Percentage      a% of b");
            Console.WriteLine(" 0  Exit");
            Console.WriteLine("==============================================");
        }

        static void Main(string[] args)
        {
            while (true)
            {
                PrintHeader();
                Console.Write("Select an option: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Please enter a valid menu number.");
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                double a, b, result;

                switch (choice)
                {
                    case 1:
                        a = ReadNumber("Enter a: ");
                        b = ReadNumber("Enter b: ");
                        result = a + b;
                        Console.WriteLine($"Result: {a} + {b} = {result}");
                        break;
                    case 2:
                        a = ReadNumber("Enter a: ");
                        b = ReadNumber("Enter b: ");
                        result = a - b;
                        Console.WriteLine($"Result: {a} - {b} = {result}");
                        break;
                    case 3:
                        a = ReadNumber("Enter a: ");
                        b = ReadNumber("Enter b: ");
                        result = a * b;
                        Console.WriteLine($"Result: {a} * {b} = {result}");
                        break;
                    case 4:
                        a = ReadNumber("Enter a: ");
                        b = ReadNumber("Enter b: ");
                        if (b == 0)
                        {
                            Console.WriteLine("Error: division by zero.");
                        }
                        else
                        {
                            result = a / b;
                            Console.WriteLine($"Result: {a} / {b} = {result}");
                        }
                        break;
                    case 5:
                        a = ReadNumber("Enter base a: ");
                        b = ReadNumber("Enter exponent b: ");
                        result = Math.Pow(a, b);
                        Console.WriteLine($"Result: {a} ^ {b} = {result}");
                        break;
                    case 6:
                        a = ReadNumber("Enter a: ");
                        if (a < 0)
                        {
                            Console.WriteLine("Error: cannot take sqrt of a negative number.");
                        }
                        else
                        {
                            Console.WriteLine($"Result: sqrt({a}) = {Math.Sqrt(a)}");
                        }
                        break;
                    case 7:
                        a = ReadNumber("Enter angle in degrees: ");
                        Console.WriteLine($"Result: sin({a}) = {Math.Sin(a * Math.PI / 180.0)}");
                        break;
                    case 8:
                        a = ReadNumber("Enter angle in degrees: ");
                        Console.WriteLine($"Result: cos({a}) = {Math.Cos(a * Math.PI / 180.0)}");
                        break;
                    case 9:
                        a = ReadNumber("Enter angle in degrees: ");
                        Console.WriteLine($"Result: tan({a}) = {Math.Tan(a * Math.PI / 180.0)}");
                        break;
                    case 10:
                        a = ReadNumber("Enter a: ");
                        if (a <= 0)
                        {
                            Console.WriteLine("Error: ln undefined for a <= 0.");
                        }
                        else
                        {
                            Console.WriteLine($"Result: ln({a}) = {Math.Log(a)}");
                        }
                        break;
                    case 11:
                        a = ReadNumber("Enter a: ");
                        if (a <= 0)
                        {
                            Console.WriteLine("Error: log10 undefined for a <= 0.");
                        }
                        else
                        {
                            Console.WriteLine($"Result: log10({a}) = {Math.Log10(a)}");
                        }
                        break;
                    case 12:
                        int n = (int)ReadNumber("Enter a non-negative integer n: ");
                        if (n < 0)
                        {
                            Console.WriteLine("Error: factorial undefined for negative numbers.");
                        }
                        else
                        {
                            Console.WriteLine($"Result: {n}! = {Factorial(n)}");
                        }
                        break;
                    case 13:
                        a = ReadNumber("Enter exponent a: ");
                        Console.WriteLine($"Result: e^{a} = {Math.Exp(a)}");
                        break;
                    case 14:
                        a = ReadNumber("Enter percentage a (e.g. 20 for 20%): ");
                        b = ReadNumber("Enter value b: ");
                        result = (a / 100.0) * b;
                        Console.WriteLine($"Result: {a}% of {b} = {result}");
                        break;
                    default:
                        Console.WriteLine("Invalid option, please choose a number from the menu.");
                        break;
                }
            }
        }
    }
}
