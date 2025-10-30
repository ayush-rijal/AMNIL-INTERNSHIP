using StudentDatabase.Data;
using StudentDatabase.Services;
using System;

namespace StudentDatabase
{
    internal class Program
    {
        static void Main()
        {
            //Creates a new database context instance.
            using var context = new SchoolContext();
            context.Database.EnsureCreated();//Creates the database if it does not already exist.

            var service = new QueryService(context);
            service.SeedData();



            service.GetStudentsInCourse("Calculus");
            service.GetAverageGradesPerCourse();
            service.GetTopStudentsByGPA();
        }
    }
}
