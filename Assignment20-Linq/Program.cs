//•Assignment:

//Create a list of students with properties: Name, Age, Grade, Major.
//•
//•Use LINQ to:
//•• Filter students by grade (A students only)
//•• Sort students by age
//•• Group students by major
//•• Calculate average grade


using System;
using System.Linq;
namespace StudentManagement
{
    internal class Program
    {
        class Student
        {
            public string? Name { get; set; }
            public int Age { get; set; }
            public string? Grade {  get; set; }
            public string? Major {  get; set; }
        }


        static void Main(string[] args)
        {
            // Create list of students
            List<Student> students = new List<Student>
            {
                new Student { Name = "Ram", Age = 21, Grade = "A", Major = "Computer Science" },
                new Student { Name = "Shyam", Age = 22, Grade = "B", Major = "Social Science" },
                new Student { Name = "Gita", Age = 23, Grade = "C", Major = "Geographical Science" },
                new Student { Name = "Rita", Age = 24, Grade = "D", Major = "Astronomical Science" },
                new Student { Name = "Rajesh", Age = 25, Grade = "F", Major = "Mathematics" }
            };

            //Applying LINQ operations
            //Filter student by Grade A
            var gradeStudents =
               from s in students
               where s.Grade == "A"
               select s;

            Console.WriteLine("A Students:");
            foreach (var s in gradeStudents)
                Console.WriteLine($"Name:{s.Name} Age:{s.Age} Grade:{s.Grade} Major:{s.Major}");


            //sort by age
            
            var sortedByAge =
                from s in students
                orderby s.Age
                select s;

            Console.WriteLine("\nStudents sorted by Age:");
            foreach (var s in sortedByAge)
                Console.WriteLine($"Name :{s.Name} Age:{s.Age} Grade: {s.Grade} Major: {s.Major}");

            //  Group students by Major
            var groupedByMajor =
                from s in students
                group s by s.Major into g
                select g;

            Console.WriteLine("\nStudents grouped by Major:");
            foreach (var group in groupedByMajor)
            {
                Console.WriteLine($"Major: {group.Key}");
                foreach (var s in group)
                    Console.WriteLine($" Name: {s.Name} Age {s.Age} Grade:{s.Grade}");
            }

            //  Calculate average grade points
            Dictionary<string, int> gradePoints = new Dictionary<string, int>
            {
                {"A", 4},
                {"B", 3},
                {"C", 2},
                {"D", 1},
                {"F", 0}
            };

            double averageGrade = (
                from s in students
                select gradePoints[s.Grade ?? "F"]
            ).Average();

            Console.WriteLine($"\nAverage Grade Points: {averageGrade:F2}");

        }
    }

}