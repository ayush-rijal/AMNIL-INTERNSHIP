using System;

class Program
{
    static void Main()
    {
        double principleAmount;
        double rate;
        int number;
        int time;



        Console.WriteLine("Please enter a principleAmount:");
        while (!double.TryParse(Console.ReadLine(), out principleAmount) || principleAmount < 0)
        {
            Console.WriteLine("\n!!!!!Please enter correct positive value!!!!!");
        }

        Console.WriteLine("\nPlease enter a rate:");
        while (!double.TryParse(Console.ReadLine(), out rate)|| rate<0)
        {
            Console.WriteLine("\n!!!!!Please enter correct positive value!!!!!");
        }


        Console.WriteLine("\nPlease enter a compounding number:");
        while (!int.TryParse(Console.ReadLine(), out number)|| number<=0)
        {
            Console.WriteLine("\n!!!Please enter correct positive value and number should not be 0!!!");
        }

        Console.WriteLine("\nPlease enter a time:");
        while (!int.TryParse(Console.ReadLine(), out time)||time<=0)
        {
            Console.WriteLine("\n!!!!!Please enter correct positive value!!!!!");
        }



        double TotalAmount = Math.Round(principleAmount * Math.Pow((1 +  (rate/100) / number), number * time), 3);

        Console.WriteLine($"\nTotal Amount is Rs:{TotalAmount}");

        double InterestAmount = Math.Round((TotalAmount - principleAmount), 3);
        Console.WriteLine($"Compound Interest Value is Rs:{InterestAmount}");







    }


}



////principleAmount = readDouble();


////static double readDouble()
////{
////    double value;
////    while (!double.TryParse(Console.ReadLine(), out value))
////    {
////        Console.WriteLine("Invalid input. Please enter a valid rate:");
////    }
////    return value;

////}