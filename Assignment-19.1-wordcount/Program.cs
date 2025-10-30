
using System;
using System.Collections.Generic;

/// <summary>
/// class for  the word frequency counter
/// </summary>
class WordFrequencyCounter
{
    private Dictionary<string, int> wordCounts = new Dictionary<string, int>();

    // Method to count words
    public void CountWords(string text)
    {
        string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts[lowerWord] = 1;
            }
        }
    }

    // Method to display results
    public void DisplayWordFrequencies()
    {
        Console.WriteLine("\nWord Frequency:");
        foreach (KeyValuePair<string,int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key} : {pair.Value}");
        }
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a sentence:");
        string input = Console.ReadLine()??string.Empty;

        // Create object of WordFrequencyCounter
        WordFrequencyCounter counter = new WordFrequencyCounter();

        // Call methods
        counter.CountWords(input);
        counter.DisplayWordFrequencies();
    }
}
