using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {
      
        string input;

        do
        {
            Console.WriteLine("Enter valid sentence:");
            input = Console.ReadLine() ?? string.Empty;
        }
        while (string.IsNullOrWhiteSpace(input));
        Program.FinalMethod(input);
        
             
    }

    //final method where all other methods are being called
   public static void FinalMethod(string input)
    {
        int wordCount;
        StringUtilities.CountWords(input,out wordCount);
        Console.WriteLine($"\nThe total number of words in given input: {wordCount}");


        string reversed;
        StringUtilities.ReverseString(input,out reversed);
        Console.WriteLine("\nReversed string: " + reversed);

        ref string refInput = ref input;
        Console.WriteLine($"\n {refInput}");
      

        StringUtilities.RemoveSpaces(ref refInput);
        Console.WriteLine($"\nString after spaces are removed is : {refInput}");



        StringUtilities.IsPalindrome(ref refInput,out bool isPalindrome);
        Console.WriteLine(isPalindrome ? "\nIts a palindrome" : "\nIts not a palindrome");

    }


    class StringUtilities
    {
        //method for counting words
        public static void CountWords(string input,out int wordCount)
        {

            string[] wordsArray = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            wordCount = wordsArray.Length;
        }

        public static void ReverseString(string input, out string reversed)
        {
             reversed = "";


            for (int i = input.Length - 1; i >= 0; i--)
            {
                reversed += input[i];
            }

         
        }
         public static void RemoveSpaces(ref string input)
        {
             string newString = "";
            string[] removedSpaces = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var c in removedSpaces)
            {
                newString = newString + c;
            }
             input =  newString;
            //string[] parts = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            //input = string.Join("", parts);


        }
        public static void IsPalindrome(ref string input,out bool isPalindrome)
        {
            string originalInput = input.ToLower();

             ReverseString(originalInput,out string reversedInput);

            if (originalInput == reversedInput)
            {
                isPalindrome = true;
            }
            else
            {
                isPalindrome = false;
            }

        }

    




    }
}
