using System;
using System.IO;

namespace TextFileProcessorApp
{
    class TextFileProcessor
    {
        private string filePath;

        // Constructor
        public TextFileProcessor(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("File not found at: " + path);
            }
            filePath = path;
        }

        // Method to count lines, words, and characters
        public void CountText()
        {
            int lineCount = 0;
            int wordCount = 0;
            int charCount = 0;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineCount++;
                    wordCount += line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
                    charCount += line.Length;
                }
            }

            Console.WriteLine($"Lines: {lineCount}");
            Console.WriteLine($"Words: {wordCount}");
            Console.WriteLine($"Characters: {charCount}");
        }

        // Easy backup method
        public void CreateBackup()
        {
            string backupPath = filePath + "_backup";  // just add _backup
            File.Copy(filePath, backupPath, true);     // overwrite if exists
            Console.WriteLine("Backup created: " + backupPath);
        }

        // Method to search for text in the file
        public void SearchText(string searchText)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                int lineNumber = 1;
                bool found = false;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Contains(searchText))
                    {
                        Console.WriteLine($"Found '{searchText}' on line {lineNumber}: {line}");
                        found = true;
                    }
                    lineNumber++;
                }
                if (!found)
                {
                    Console.WriteLine($"'{searchText}' not found in file.");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the path of the file: ");
            string path = Console.ReadLine();

            try
            {
                TextFileProcessor processor = new TextFileProcessor(path);

                // Count lines, words, characters
                processor.CountText();
                Console.WriteLine();

                // Create backup
                processor.CreateBackup();
                Console.WriteLine();

                // Search for text
                Console.Write("Enter text to search: ");
                string searchText = Console.ReadLine();
                processor.SearchText(searchText);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
