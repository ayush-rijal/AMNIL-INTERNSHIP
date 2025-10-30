using System;

class PersonalInfoCollector
{
    static void Main()
    {
       
        Console.WriteLine("***Task3 - Personal Information Collector***");
        

        
        Console.Write("Please enter your name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Please enter your age: ");
        int age = int.Parse(Console.ReadLine() ?? "0");
        //int.TryParse(Console.ReadLine(), out int age);

        Console.Write("Please enter your city: ");
        string city = Console.ReadLine() ?? string.Empty;

        Console.Write("Please enter your favorite hobby: ");
        string hobby = Console.ReadLine() ?? "";

        
        int currentYear = DateTime.Now.Year;
        int birthYear = currentYear - age;

        Console.WriteLine();
        Console.WriteLine("**** Information Summary ****");
        Console.WriteLine();

        // Display formatted summary
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age} years old");
        Console.WriteLine($"City: {city}");
        Console.WriteLine($"Favorite Hobby: {hobby}");
        Console.WriteLine($"Birth Year (approx.): {birthYear}");

        Console.WriteLine();
        Console.WriteLine(
            $"I am {name}! My address is {city}. I love playing {hobby}. I was approx born around {birthYear}. I am enjoying my internship with OM DAI"
        );
    }
}
