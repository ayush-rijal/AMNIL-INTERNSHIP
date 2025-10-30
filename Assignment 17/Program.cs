/// <summary>
/// BankAccount Class containing balance and withdraw method;
/// </summary>
public class BankAccount
{
    public double Balance {  get; set; }
    public void Withdraw(double amount)
    {
        if (amount > this.Balance) throw new InsufficientFundsException("Not enough balance");
        else {
            double newBalance = this.Balance - amount;
            Console.WriteLine($"New balance is {newBalance} ");

        }
    }
}
/// <summary>
/// InsufficientFunds Custom Exception
/// </summary>
public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message):base(message) { }
}

 
class Program
{
    static void Main()
    {
        //Exception handling with try and catch 
        try
        {
            Console.WriteLine("When balance amount is 1000 and withdraw amount is 500 ");
            BankAccount bankAccount1 = new BankAccount { Balance = 1000 };
            bankAccount1.Withdraw(500);

            Console.WriteLine("When balance amount is 1000 and withdraw amount is 1500 ");
            BankAccount bankAccount2 = new BankAccount { Balance = 1000 };
            bankAccount2.Withdraw(1500);
        }
        catch (InsufficientFundsException ex) //Custom exception for insufficient funds
        {
            Console.WriteLine($"\nError: {ex.Message}.");
        }
        catch (Exception ex) //General Exception .
        {
            Console.WriteLine($"\nError: {ex.Message}.");
        }
        finally
        {
            Console.WriteLine("Transaction completed !! Work,earn and update your bank balance!!  ");
        }


    }
}