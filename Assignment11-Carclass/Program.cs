
using System;

/// <summary>
/// Car class where car make model year and color is defined.
/// Also contains some functional method like start stop and accelerate
/// </summary>
class Car
{
    public string? Make { get; set; }
    public string? Model { get; set; }

    public int Year { get; set; }
    public string? Color { get; set; }


    //default constructor
    public Car()
    {
        Make = "Toyota";
        Model = "Corolla";
        Year = 2001;
        Color = "Black";
    }
    //parameterized constructor
    public Car(string make, string model, int year, string color)
    {
        this.Make = make;
        this.Model = model;
        this.Year = year;
        this.Color = color;
    }

    public void Start()
    {
        Console.WriteLine("\n---------------------");
        Console.WriteLine("Car is started");
    }


    public void Stop()
    {
        Console.WriteLine("\nCar is stopped");
    }

    public void Accelerate()
    {
        Console.WriteLine("\nAccelerated high !!");
        Console.WriteLine("\n---------------------");


    }

    public void GetInfo()
    {
        Console.WriteLine("\nCar Information is :");
        Console.WriteLine($"\nCar Make is {Make} .\nCar Model is {Model}.\nCar Manufactured year is {Year} .\nCar Color is {Color}. ");
    }


}
/// <summary>
/// Program class which contains Main method and ReadParameter method.
/// </summary>
class Program
{
    static void Main()
    {

        //Calling the default constructor
        Console.WriteLine("\nCalling the default constructor of class Car");

        Car defaultCar= new Car();
        defaultCar.GetInfo();

        ReadParameter(out string make, out string model, out int year, out string color);
        Car car1 = new Car(make,model,year,color);
        car1.Start();
        car1.Stop();
        car1.Accelerate();
        car1.GetInfo();
    }
    static void ReadParameter(out string make, out string model, out int year, out string color)
    {

        Console.WriteLine("\n\nEnter the make,model,year,and color of car as listed above:\n ");


        make = Console.ReadLine()??string.Empty;
        model = Console.ReadLine() ?? string.Empty;
        int.TryParse(Console.ReadLine(), out year);
        color = Console.ReadLine() ?? string.Empty;


    }

}


