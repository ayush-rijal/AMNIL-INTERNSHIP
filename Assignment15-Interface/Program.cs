//• Create interfaces: IFlyable, ISwimmable, IDrivable
//• Implement these interfaces in appropriate classes


using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Security.AccessControl;


/// <summary>
/// Interface containing isFlying method
/// </summary>
interface IFlyable
{
    void isFlying();
}

/// <summary>
/// Interface containing isSwimmable method
/// </summary>
interface ISwimmable
{
    void isSwimmable();

}
/// <summary>
/// Interface containing isDrivablemethod
/// </summary>
interface IDrivable
{
    void isDrivable();
}

/// <summary>
/// Swan class inheriting IFlyable and Iswimmable
/// </summary>
class Swan : IFlyable, ISwimmable
{
   public void isFlying()
    {
        Console.WriteLine("Swan is Flying");
    }

    public void isSwimmable()
    {
        Console.WriteLine("Swan is Swimming");
    }
 
}
/// <summary>
/// Sailing class inheriting IDrivable and Iswimmable
/// </summary>
class SailingCar : ISwimmable,IDrivable
{
    public void isSwimmable()
    {
        Console.WriteLine("SailingCar is Swimming\n");
    }
    public void isDrivable()
    {
        Console.WriteLine("SailingCar is Driving\n");
    }



}
/// <summary>
/// FlyingTruck class inheriting IFlyable and IDrivable
/// </summary>
class FlyingTruck : IFlyable, IDrivable
{
    public void isFlying()
    {
        Console.WriteLine("FlyingTruck is Flying\n");
    }

    public void isDrivable()
    {
        Console.WriteLine("FlyingTruck is Driving");
    }


}

class Program
{
    static void Main()
    {

        IFlyable[] flyables = { new Swan(),new FlyingTruck()};
        IDrivable[]drivables={ new FlyingTruck(), new SailingCar() };
        ISwimmable[]swimmables={ new Swan(), new SailingCar() };

    

        foreach (IFlyable flyable in flyables)
        {
            flyable.isFlying();

        }
        foreach (ISwimmable swimmable in swimmables)
        {
            swimmable.isSwimmable();

        }
        foreach (IDrivable drivable in drivables)
        {
            drivable.isDrivable();

        }

   

    }
}