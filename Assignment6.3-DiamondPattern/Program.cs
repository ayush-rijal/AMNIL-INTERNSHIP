using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter the depth of triangle");
        int depth = int.Parse(Console.ReadLine() ?? "8");//default depth to 8 if not selected


        //Loop to create a triangle pattern
        for (int i = 5; i <= depth; i++)
        {
            //space starting from the start

            for (int j = depth; j >= i; j--)
            {
                Console.Write(" ");
            }
            for (int k = 1; k <= 2 * i - 1; k++)
            {
                //Check even index
                if (k % 2 == 0)
                {
                    Console.Write('-');
                }
                else
                {
                    Console.Write($"*");
                }
            }
            Console.WriteLine();

        }
    }
}




//This can also be implemented

/*for (int k = 1; k <= i; k++)
//{
//    Console.Write("* ");

}*/


//string input = Console.ReadLine();
//if (string.IsNullOrEmpty(input))
//    input = "*"; // default

//char c = char.Parse(input);



























