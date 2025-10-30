using System;
class Program
{
    static void Main()
    {
        int choice = 0;
        Console.WriteLine("\nModified Calculator");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");

        while(!(int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 5)){
            Console.Write("Plz Choose an valid option (1-5): ");
       }
        


        Console.WriteLine("Enter first number: ");
        double num1 = ReadDouble();

        Console.WriteLine("Enter second number: ");
        double num2 = ReadDouble();

        if (choice == 4)
        {
            while (num2 == 0)
            {
                Console.WriteLine("Divison by 0 is not allowed .Please enter again");
                num2 = ReadDouble();
            }
        }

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
                Divide(num1, num2);
                break;
           
            default:
                Console.WriteLine("Invalid choice. Please select between 1 and 5.");
                break;
        }
    }

    static double Add(double x, double y)
    {
        double result = x + y;
        Console.WriteLine($"The addition is {result}");
        return result;
    }

    static double Multiply(double x, double y)
    {
        double result = x * y;
        Console.WriteLine($"The multiplication is {result}");
        return result;
    }

    static double Subtract(double x, double y)
    {
        double result = x - y;
        Console.WriteLine($"The subtraction is {result}");
        return result;
    }

    static double Divide(double x, double y)
    {
        double result = x / y;
        Console.WriteLine($"The division is {result}");
        return result;
    }

    static double ReadDouble()
    {
        double num;
        while (!double.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Please enter valid number");
        }
        return num;
    }
}
