//Assignment-5.1
/*<summary>
Grade Calculator
 A>=80
70<=B<=79
 60<=C<=70
 45<=D<=59
 F<=44
</summary>
*/

using System;

class Program
{
    static void Main()
    {
        double marks;
        Console.WriteLine("Please Enter your marks (0-100)");
        while (!double.TryParse(Console.ReadLine(), out marks) || marks < 0)
        {
            Console.WriteLine("\n !!! Please Enter valid marks");
        }

        if (marks >= 80)
        {
            Console.WriteLine("Your Grade is: A");
        }
        if (marks > 44)
        {
            if (marks>=45 && marks <= 59)
            {
                Console.WriteLine("Your Grade is D");
            }
            if (marks >= 60 && marks <= 69)
            {
                Console.WriteLine("Your Grade is C");
            }
            if (marks >= 70 && marks <= 79)
            {
                Console.WriteLine("Your Grade is B");
            }

        }
        else if (marks <= 44)
        {
            Console.WriteLine("Your Grade is F");

        }
      
    }





    //static double ReadDouble(string message)
    //{
    //    double marks;
    //    while (!double.TryParse(Console.ReadLine(), out  marks) || marks < 0)
    //    {
    //        Console.WriteLine("Please Enter valid marks");
    //    }
    //    return marks;
    //}
}
