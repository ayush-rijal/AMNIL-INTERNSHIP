
////////•• Create a 'Student Records System' that saves student info to CSV.
//////using System;
//////using System.Collections.Generic;
//////using System.IO;




//////namespace Task
//////{
//////    internal class Program
//////    {
//////        class Student
//////        {
//////            public string Name { get; set; }
//////            public int Age { get; set; }
//////            public char Grade { get; set; }
//////        }

//////        static void Main()
//////        {
//////            // Step 2.1: Create a list to store students
//////            List<Student> students = new List<Student>();
//////            // Step 2.2: Add students to the list
//////            students.Add(new Student { Name = "Ayush", Age = 21, Grade = 'A' });
//////            students.Add(new Student { Name = "Charlie", Age = 22, Grade = 'B' });
//////            students.Add(new Student { Name = "Yoginath", Age = 20, Grade = 'A' });

//////            // Step 2.3: Display all students in memory
//////            Console.WriteLine("Students currently in memory:");
//////            foreach (var student in students)
//////            {
//////                Console.WriteLine($"Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
//////            }




//////            SaveToCSV(students, "students.csv");
//////            Console.WriteLine("Students saved to students.csv successfully!");




//////        }
//////        static void SaveToCSV(List<Student> students, string filePath)
//////        {
//////            List<string> lines = new List<string>();

//////            lines.Add("Name,Age,Grade");

//////            // Add each student's data
//////            foreach (var student in students)
//////            {
//////                lines.Add($"{student.Name},{student.Age},{student.Grade}");
//////            }
//////            Console.WriteLine("\n");

//////            foreach(var line in lines)
//////            {
//////                Console.WriteLine($"{line}");
//////            }
//////            File.WriteAllLines(filePath, lines);


//////        }


//////    }
//////}



//////•• Implement JSON serialization for configuration settings.
////using System.Text.Json;
////using System.IO;
////class Config
////{
////    public string FilePath { get; set; }
////    public bool AutoSave { get; set; }
////    public int MaxStudents { get; set; }
////    public string Theme { get; set; }
////    public bool EnableNotifications { get; set; }


////}

////class Program
////{

////    static void Main()
////    {
////        Config config = new Config
////        {
////            FilePath = "students.csv",
////            AutoSave = true,
////            MaxStudents = 100,
////            Theme = "dark",
////            EnableNotifications = true


////        }; 

////    string jsonString = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
////    File.WriteAllText("config.json", jsonString);
////        Console.WriteLine($"Successfully implemented JSON serialization  for configuration settings");

////    }



////}


//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Text.Json;

//// Define the Product class
//class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public int Quantity { get; set; }
//    public double Price { get; set; }
//    public string Category { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        string filePath = "products.json";

//        // Load existing products from JSON (if any)
//        List<Product> products = LoadProducts(filePath);

//        // Add sample products
//        products.Add(new Product { Id = 1, Name = "WhiteBoard", Quantity = 5, Price = 1200.50, Category = "Stationery" });
//        products.Add(new Product { Id = 2, Name = "Drone", Quantity = 50, Price = 150000.99, Category = "Electronics" });
//        products.Add(new Product { Id = 3, Name = "Car", Quantity = 2, Price = 20000000.50, Category = "Transportation" });

//        //  Save products to JSON
//        SaveProducts(products, filePath);
//        Console.WriteLine("Products saved to products.json successfully!");

//        // Display all products
//        Console.WriteLine("\nProducts in Inventory:");
//        foreach (var p in products)
//        {
//            Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Quantity: {p.Quantity}, Price: {p.Price}, Category: {p.Category}");
//        }
//    }

//    // Function to save products to JSON
//    static void SaveProducts(List<Product> products, string filePath)
//    {
//        string jsonString = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });
//        File.WriteAllText(filePath, jsonString);
//    }

//    // Function to load products from JSON
//    static List<Product> LoadProducts(string filePath)
//    {
//        if (!File.Exists(filePath))
//        {
//            // No file yet, return empty list
//            return new List<Product>();
//        }

//        string jsonFromFile = File.ReadAllText(filePath);
//        var products = JsonSerializer.Deserialize<List<Product>>(jsonFromFile);

//        // Handle null in case the file is empty or malformed
//        return products ?? new List<Product>();
//    }
//}


using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        // File names
        string csvFile = "students.csv";
        string jsonFile = "products.json";
        string csvFromJsonFile = "products_from_json.csv";

        //  CSV to JSON 
        var lines = File.ReadAllLines(csvFile);
        var products = new List<Product>();

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            var parts = lines[i].Split(',');
            products.Add(new Product { Name = parts[0], Price = double.Parse(parts[1]) });
        }

        string jsonString = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonFile, jsonString);
        Console.WriteLine("CSV converted to JSON successfully!");

        // JSON to CSV
        string jsonFromFile = File.ReadAllText(jsonFile);
        var productsFromJson = JsonSerializer.Deserialize<List<Product>>(jsonFromFile);

        using (StreamWriter sw = new StreamWriter(csvFromJsonFile))
        {
            sw.WriteLine("Name,Price"); // header
            foreach (var p in productsFromJson)
            {
                sw.WriteLine($"{p.Name},{p.Price}");
            }
        }
        Console.WriteLine("JSON converted back to CSV successfully!");
    }
}
