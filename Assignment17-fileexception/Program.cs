using System;
using System.IO;

/// <summary>
/// Program class describing filexception handling
/// </summary>
class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("=== File Reader Program ===");
            //Takes file path input from the user
            Console.Write("Enter the full file path (e.g., E:\\numbers.txt): ");
            string filePath = Console.ReadLine() ?? "";

            // Read the content from the  given file
            string[] lines = File.ReadAllLines(filePath);

            int totalSum = 0;

            Console.WriteLine("\nReading file contents:");

            foreach (string line in lines)
            {
                Console.WriteLine(line);

                // Split line by spaces in case there are multiple numbers
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    try
                    {
                        int number = int.Parse(part); // may throw FormatException
                        totalSum += number;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"Skipping invalid number: \"{part}\"");
                    }
                }
            }

            Console.WriteLine($"\nTotal sum of numbers: {totalSum}");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($" File not found: {ex.Message}");
        }
        catch (FormatException ex)
        {
            // This catches any unexpected format issues 
            Console.WriteLine($" Format error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nProgram ended. Press any key to exit");
            Console.ReadKey();
        }
    }
}
