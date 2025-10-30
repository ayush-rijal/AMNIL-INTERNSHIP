using System;
class Program
{
    static void Main()
    {
        bool isPlay = true;
        string computerChoice;
        string humanChoice;
        string[] choices = { "rock", "paper", "scissor" }; //Array of choices
        Random rd = new Random();//for random choice
        
        Console.Write(" !!!Lets play game!!! ");


        while (isPlay)
        {
            Console.WriteLine("\nMake your choice(ROCK,PAPER,SCISSOR):");
            int n = rd.Next(choices.Length);//to get random value from the length
            computerChoice = choices[n];

            humanChoice = Console.ReadLine() ?? string.Empty.ToLower();



            Console.WriteLine($"\nYour Choice:{humanChoice}\nComputer Choice:{computerChoice}\n");

            string message = checkWinner(humanChoice, computerChoice);
            Console.WriteLine(message+"\n");

            Console.WriteLine("Do you want to Play Again(yes/no)");
            string Play = (Console.ReadLine() ?? string.Empty).ToLower();
            if (Play == "yes")
            {
                isPlay = true;
            }
            else 
            {
                isPlay = false;
            }

        }

    }

    //function to check winner
    static string checkWinner(string humanChoice, string computerChoice)
    {
        string message;
        if (humanChoice == computerChoice)
        {
            message = "You draw the game!!";
            return message;
        }
        switch (humanChoice)
        {
            case "rock":
                if (computerChoice == "scissor")
                {
                    message = "You won!!";
                }
                else
                {
                    message = "You lose!!";
                }
                break;
            case "paper":
                if (computerChoice == "rock")
                {
                    message = "You won!!";
                }
                else
                {
                    message = "You lose!!";
                }
                break;
            case "scissor":
                if (computerChoice == "paper")
                {
                    message = "You won!!";
                }
                else
                {
                    message = "You lose!!";
                }
                break;
            default:
                message = "Please enter valid choice (rock,paper,scissor)";
                break;

        }





        return message;

    }
}