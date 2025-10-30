//Assignment 14

using System;

/// <summary>
/// Shape class that contains fields ,properties and methods to find area
/// </summary>
class Shape
{
    //Fields
    private float length;
    private float breadth;
    private float radius;
    
    //Properties
    public float Length
    {
        get => length;
        set
        {
            if (value < 0) throw new InvalidOperationException("Length should have positive value");
            else length = value;
        }
    }
    public float Breadth
    {
        get => breadth;
        set
        {
            if (value < 0) throw new InvalidOperationException("Breadth should have positive value");
            else breadth = value;
        }
    }
    public float Radius
    {
        get => radius;
        set
        {
            if (value < 0) throw new InvalidOperationException("Radius should have positive value");
            else radius = value;
        }
    }

    //Base virtual function to calculateArea
    public virtual void CalculateArea(string shape)
    {
        Console.WriteLine($"Area of {shape} is:");
    }


}

/// <summary>
/// Rectangle class that inherits Shape class
/// </summary>
class Rectangle:Shape
{
    //Override base calculateArea
    public override void CalculateArea(string shape)
    {
        base.CalculateArea(shape);
        double Area = Math.Round(Length * Breadth, 3);
        Console.WriteLine($"{Area} meter square");

    }

    public Rectangle(float length, float breadth)
    {
        this.Length = length;
        this.Breadth = breadth;
     

    }

}

/// <summary>
/// Circle class that inherits shape base class
/// </summary>
class Circle : Shape
{
    
    public override void CalculateArea(string shape)
    {
        base.CalculateArea(shape);
        double Area = Math.Round(Math.PI*Math.Pow(Radius,2), 3);
        Console.WriteLine($"{Area} meter square");

    }

    public Circle(float radius)
    {
        this.Radius = radius;
       
    }

}
/// <summary>
/// Program class containing main method
/// </summary>
class Program
{
    static void Main()
    {
        try
        {
            RectangleParameters(out float length, out float breadth);
            Rectangle rectangle = new Rectangle(length, breadth);
            rectangle.CalculateArea("Rectangle");
            CircleParameters(out float radius);
            Circle circle = new Circle(radius);
            circle.CalculateArea("Circle");
        }
      
        catch (Exception e)
        {
            Console.WriteLine($"Exception:{e.Message}");
        }


    }

    //Takes Rectangle Input Parameters
    static void RectangleParameters(out float length,out float breadth)
    {
        ReadFloat("Enter the length of the rectangle in meter", out length);
        ReadFloat("Enter the breadth of the rectangle in meter", out breadth);

    }

    //Takes Circle Input Parameters
    static void CircleParameters(out float radius)
    {
        ReadFloat("\nEnter the radius of the circle in meter",out  radius);

    }

    //Takes validated float input
    static void ReadFloat(string message,out float value)
    {
        Console.WriteLine(message);
        do
        {
            if (!float.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Enter valid positive value");
            }
            else
            {
                break;
            }
        }while(true);
    }





}