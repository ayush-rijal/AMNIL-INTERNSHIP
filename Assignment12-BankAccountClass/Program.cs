using System;
using System.Numerics;

/// <summary>
/// BankAccount class contains Deposit,Withdraw and GetBalance method.
/// There is field and properties with validation.
/// </summary>

class BankAccount
{
    public string ownerName {  get; set; }
    public BigInteger accountNumber {  get; set; }
    private float balance;
    public float Balance
    {
        set
        {
            if (value < 0) throw new InvalidOperationException("No negative balance"); //this exception will be caught at main method;
            else this.balance = value;

        }
        get
        {

            return this.balance;
        }

    }


    // Default constructor;
    public BankAccount() : this("No ownerName Provided", 0, 0)
    {

    }


//Parameterized Constructor
    public BankAccount(string  ownerName, BigInteger accountNumber ,float balance)
    {
        this.ownerName = ownerName;
        this.accountNumber = accountNumber;
        this.Balance = balance;
        Console.WriteLine($"\nOwner Name:{ownerName}\nAccount Number:{accountNumber}\nInitial balance is: Rs {this.balance}\n ");

        if (accountNumber!=0 &&  balance!=0) Console.WriteLine("Account Created Successfully\n");
    }

 //Method to deposit amount
    public void Deposit(float amount)
    {
        this.Balance += amount;
        GetBalance();
    }
//Method to withdraw amount
    public void WithDraw(float amount)
    {
        if (amount > this.Balance) throw new InvalidOperationException("Insufficient Balance");
        this.Balance -= amount;
        GetBalance();
    }

//Method to get balance
    public void GetBalance()
    {
        Console.WriteLine($"\nYour current Balance is: Rs {this.balance}\n");
    }

}
/// <summary>
/// Contains main method to create the bank account object and invoke the object methods
/// </summary>
class Program
{
    static void Main()
    {
        float amount=0;
        string name=string.Empty;
        BigInteger accountNumber= 0;
        float balance = 0;

        try
        {
            //Check Default Constructor
            BankAccount defaultAccount=new BankAccount();

            ReadParameters(out name,ref accountNumber,ref balance);
            BankAccount account = new BankAccount(name,accountNumber,balance);
            ReadDouble("Please enter the amount to be deposited:", ref amount);
            account.Deposit(amount);
            ReadDouble("Please enter the amount to be withdrawn:", ref amount);
            account.WithDraw(amount);
            //account.Balance = -90000;
        }
    
       catch(InvalidOperationException ex) //Invalid operation exception like negative balance will be caught here
        {
            Console.WriteLine($"{ex.Message}: Program is terminated");
        }

        
    }
    //Method to read validated positive amount
    static void ReadDouble(string message,ref float amount)
    {
      Console.WriteLine(message);
      while(!float.TryParse(Console.ReadLine(),out amount)|| amount<0)
        {
            Console.WriteLine("Enter positive value:");
        }

    }

    //Method to read validated string
    static void ReadString(string message,out string name)
    {
        Console.WriteLine(message);
        name = Console.ReadLine() ?? string.Empty;
    }
    //Method to read validated big integer
    static void ReadInt(string message,ref BigInteger accountNumber)
    {
        Console.WriteLine(message);

        while (!BigInteger.TryParse(Console.ReadLine(), out accountNumber)||accountNumber<=0)
        {
            Console.WriteLine("Enter value greater than 0:");
        }
    }

    //Method to read all parameters required for the constructor
    static void ReadParameters(out string ownerName,ref BigInteger accountNumber,ref float balance)
    {
        ReadString("Enter the owner Name:", out ownerName);
        ReadInt("Enter the account Number:",ref  accountNumber);
        ReadDouble("Enter the initial balance:",ref balance);

    }
}