using System;
class Program
{
    static void Main()
    {
        string[] days = { "Sunday","Monday","Tuesday","Wednesday", "Thursday", "Friday", "Saturday" };
        string[] temperature = new string[7];
        string[,] tracker = new string[7,2];

        for(int i = 0; i <7; i++)
        {
            Console.WriteLine($"Enter temperature for {days[i]} in degree celsius:");
            temperature[i] = Console.ReadLine() ?? string.Empty;
            tracker[i,0]=days[i];
            tracker[i, 1] = temperature[i]; 
        }
        Console.WriteLine("\n****Summary for the temperature of this Week****\n");
        for(int j = 0; j < tracker.GetLength(0); j++)
        {
            Console.WriteLine($" {days[j]} = {temperature[j]} degree celsius");
        }
    }
}