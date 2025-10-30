//Assignment:
//•1.Create an abstract class 'Vehicle' with abstract methods like Start() and Stop().
//•2.Implement derived classes 'Car', 'Motorcycle', and 'Truck'.
//•3. Create an array of vehicles and demonstrate polymorphism.


abstract class Vehicle
{
    public abstract void Start();
    public abstract void Stop();



}

class Car : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("Carr is started");
    }


    public override void Stop()
    {
        Console.WriteLine("Carr is stopped");
    }
}

class Motorcycle : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("Motorcycle is started");

    }


    public override void Stop()
    {
        Console.WriteLine("Motorcycle is stopped");
    }
}

class Truck : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("Truck is started");

    }


    public override void Stop()
    {
        Console.WriteLine("Truck is stopped");
    }
}

class Program
{
    static void Main()
    {
        Vehicle[] vehicles = new Vehicle[3];
        vehicles[0] = new Car();
        vehicles[1] = new Motorcycle();
        vehicles[2] = new Truck();

        foreach (Vehicle v in vehicles)
        {
            v.Start();
            v.Stop();
        }
    }
}