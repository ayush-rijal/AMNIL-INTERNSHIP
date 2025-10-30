using System;

/// <summary>
/// Employee class containing fields and properties for name,age and salary with constructor implemented.
/// </summary>
class Employee
{
    private string name = string.Empty;
    private int age;
    private double salary;

    //Properties implementations for the private fields

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("Name cannot be empty");
            else
                name = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 18 || value > 65)
                throw new InvalidOperationException("Age must be between 18 and 65");
            else
                age = value;
        }
    }

    public double Salary
    {
        get { return salary; }
        set
        {
            if (value <= 0)
                throw new InvalidOperationException("Salary must be positive");
            else
                salary = value;
        }
    }

    //Default Constructors
    public Employee() : this("No Name Provided", 18, 1000)
    {
        
        
    }

    //Parameterized Constructors
    public Employee(string name, int age, double salary)
    {
        this.Name = name;
        this.Age = age;
        this.Salary = salary;
       
        Console.WriteLine($"Name: {name}\nAge: {age}\nSalary: Rs. {salary}");
        
    }

    //Calculate Yearly Bonus
    public double CalculateYearlyBonus()
    {
        double result = Math.Round(this.Salary * 0.1, 3);
        return result;
    }
}

/// <summary>
/// Class to invoke Employee objects
/// </summary>
class Program
{
    static void Main()
    {
        string name = string.Empty;
        int age = 0;
        double salary = 0;

        try
        {
            //Check default constructor
            Console.WriteLine("Please Enter the value in this format"); 
           Employee defaultEmployee = new Employee();

            Console.WriteLine("\nEmployee Details:");
            // Read input for parameterized constructor
            ReadParameters(out  name, out age, out salary);
            Employee employee = new Employee(name, age, salary);

            double yearlyBonus = employee.CalculateYearlyBonus();
            Console.WriteLine($"\nThe yearly bonus for {employee.Name} is: Rs. {yearlyBonus}");

        }
        catch (InvalidOperationException ex) //Catch and display the exception
        {
            Console.WriteLine($"\nError: {ex.Message}\nProgram is terminated.");
        }
    }

    //Method to read validated string value
    static void ReadString(string message, out string name)
    {
        Console.WriteLine(message);
        name = Console.ReadLine() ?? string.Empty;

        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty. Please enter again:");
            name = Console.ReadLine() ?? string.Empty;
        }
    }

    //Method to read validated int value

    static void ReadInt(string message, out int age)
    {
        Console.WriteLine(message);
        while (!int.TryParse(Console.ReadLine(), out age) || age < 18 || age > 65)
        {
            Console.WriteLine("Enter a valid age between 18 and 65:");
        }
    }
    //Method to read validated double value

    static void ReadDouble(string message, out double salary)
    {
        Console.WriteLine(message);
        while (!double.TryParse(Console.ReadLine(), out salary) || salary <= 0)
        {
            Console.WriteLine("Enter a positive salary amount:");
        }
    }

   //Method to read parameters for the constructor  
    static void ReadParameters(out string name, out int age, out double salary)
    {
        ReadString("Enter the employee name:", out name);
        ReadInt("Enter the employee age:", out age);
        ReadDouble("Enter the employee salary:", out salary);
    }
}
