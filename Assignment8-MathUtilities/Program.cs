
using System;

class Program
{
    static void Main()
    {
        bool isRunning = true;
        Console.WriteLine("Assignment 8 \n");
        Console.WriteLine("1.CircleArea \n2.RectangleArea \n3.TriangleArea \n4.CheckPrime \n5.CheckFactorial \n6.Exit");



        while (isRunning)
        {
            Console.WriteLine($"\nPlease enter(1 / 2 / 3 / 4 / 5 / 6)");

            int choice = int.Parse(Console.ReadLine() ?? string.Empty);



            CalculateArea findArea = new CalculateArea();


            double x, y, area;

            switch (choice)
            {
                case 1:

                    Console.WriteLine("\nEnter radius in metre");
                    x = double.Parse(Console.ReadLine() ?? string.Empty);
                    area = findArea.Area(x);
                    Console.WriteLine($"Area of Circle is {area} meter square");
                    break;
                case 2:
                    Console.WriteLine("\nEnter length in metre");
                    x = double.Parse(Console.ReadLine() ?? string.Empty);
                    Console.WriteLine("Enter breadth in metre");
                    y = double.Parse(Console.ReadLine() ?? string.Empty);

                    area = findArea.Area(x, y);
                    Console.WriteLine($"Area of Rectangle is {area} metre square");

                    break;

                case 3:
                    Console.WriteLine("\nEnter base in metre");
                    x = double.Parse(Console.ReadLine() ?? string.Empty);
                    Console.WriteLine("Enter height iin metre");
                    y = double.Parse(Console.ReadLine() ?? string.Empty);
                    area = findArea.Area(x, y, "Triangle");
                    Console.WriteLine($"Area of Triangle is {area} metre square");

                    break;

                case 4:
                    IsPrime();
                    break;

                case 5:
                    Console.WriteLine("\nPlease enter the number to check the factorial");
                    int number = int.Parse(Console.ReadLine() ?? string.Empty);
                    int factorial = factorialNumber(number);
                    Console.WriteLine($"The factorial of {number} is  {factorial}");
                    break;

                case 6:
                    Console.WriteLine("Exited Successfully");
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Select valid option");


                    break;

                

            }
        }
    }

    class CalculateArea
    {
        public double Area(double x)
        {
            return 3.14 * x * x;
        }
        public double Area(double x, double y)
        {
            return x * y;
        }
        public double Area(double x, double y, string shape)
        {
            return 0.5 * x * y;
        }
    }

    static void IsPrime()
    {
        Console.WriteLine("Enter the number you want to check ");
        int number = int.Parse(Console.ReadLine());
        if (number == 1 || number == 0 || number < 0)
        {
            Console.WriteLine($"{number} is neither prime nor composite");
        }
        for (int i = 2; i <= number - 1; i++)
        {
            if (number % i == 0)
            {
                Console.WriteLine($"{number} is composite");
                return;
            }



        }
        Console.WriteLine($"{number} is Prime");
    }


    static int factorialNumber(int number)
    {
        int factorial = 1;
        if (number <= 1)
        {
            return 1;
        }
        factorial = number * factorialNumber(number - 1);
            
        return factorial;
     
       
    }

 }
   
  
    
    

