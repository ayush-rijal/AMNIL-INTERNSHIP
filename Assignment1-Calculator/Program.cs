using System;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nModified Calculator");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Exit");
            Console.Write("Plz Choose an option (1-5): ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number between 1-5.");
                continue;
            }

            if (choice == 5)
            {
                Console.WriteLine("Exiting...");
                break;
            }

            Console.Write("Enter first number: ");
            double num1 = ReadDouble();

            Console.Write("Enter second number: ");
            double num2 = ReadDouble();

            switch (choice)
            {
                case 1:
                    Add(num1, num2);
                    break;
                case 2:
                    Subtract(num1, num2);
                    break;
                case 3:
                    Multiply(num1, num2);
                    break;
                case 4:
                    if (num2 == 0)
                        Console.WriteLine("Division by zero is not allowed.");
                    else
                        Divide(num1, num2);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select between 1 and 5.");
                    break;
            }
        }
    }

   
    static double Add(double x, double y)
    {
        double result = x + y;
        Console.WriteLine($"{x} + {y} = {result}");
        return result;
    }


    static double Subtract(double x, double y)
    {
        double result = x - y;
        Console.WriteLine($"{x} - {y} = {result}");
        return result;
    }

    
    static double Multiply(double x, double y)
    {
        double result = x * y;
        Console.WriteLine($"{x} * {y} = {result}");
        return result;
    }

    
    static double Divide(double x, double y)
    {
        double result = x / y;
        Console.WriteLine($"{x} / {y} = {result:F2}");
        return result;
    }

    // Safe input method
    static double ReadDouble()
    {
        double num;
        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Please enter a valid number: ");
        }
        return num;
    }
}
