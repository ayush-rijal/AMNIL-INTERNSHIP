using System;

class Program
{
    //To calculate the sum of all the even numbers
    static void Main()
    {
        Console.Write("The even numbers that lies between 1 and 100 are: \n");
        int result=0;
        for (int i = 1; i <= 100; i++)
        {

           if(i%2 != 0){
                Console.Write($"{i+1},");
              continue;
          }
            result=result+i;
        }
        Console.WriteLine($"\n \nTheir Sum is {result}");
    }
}