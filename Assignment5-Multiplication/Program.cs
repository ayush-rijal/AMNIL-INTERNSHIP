using System;

class Program
{
    static void Main()
    { int result = 1; //initialize to 1
        for (int i=1; i <= 10; i++)
        {
            Console.WriteLine($"\nTable for {i}\n");
            for (int j = 1; j <= 10; j++)
            {
               result = i * j;
               Console.WriteLine($"{i}*{j}={result}");
            }
            Console.WriteLine("\t");
        }
    }
}