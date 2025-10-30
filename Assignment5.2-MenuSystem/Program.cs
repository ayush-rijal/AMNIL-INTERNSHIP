using System;

class Program
{
    static void Main()
    {
        int Choice;
        Console.WriteLine("**Simple Menu System**");
        Console.WriteLine(" 1.Add\n 2.Edit\n 3.Delete\n 4.Exit");
        Console.WriteLine("Press(1-4)\n");

        while(!int.TryParse(Console.ReadLine(),out  Choice) ||( Choice<1 || Choice>4))
        {
            Console.WriteLine("Please enter a valid choice");
        }

        switch (Choice)
        {
            case 1:Console.WriteLine("Added successfully !!");
                    break;
            case 2:
                Console.WriteLine("Edited successfully !!");
                    break;
            case 3:
                Console.WriteLine("Deleted successfully !!");
                    break;
            case 4:
                Console.WriteLine("Exited Successfully !!");
                return;
                
            default: Console.WriteLine("Invalid choice");
                break;

        }


    }
}