using Microsoft.EntityFrameworkCore;
using StudentDatabase.Data;
using StudentDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDatabase.Services
{
    internal class QueryService
    {
        private SchoolContext _context;
        
        public QueryService(SchoolContext context)
        {
            _context = context;
        }
        //Seed Data
        public void SeedData()
        {
            if (_context.Students.Any())
            {
                return;
            }
            var s1 = new Student { Name = "Ayush" };
            var s2 = new Student { Name = "Maya" };
            var s3 = new Student { Name = "Ramesh" };

            var c1 = new Course { Title = "Calculus", CreditHours = 4 };
            var c2 = new Course { Title = "Physics", CreditHours = 3 };
            var c3 = new Course { Title = "History", CreditHours = 2 };

            s1.Courses.AddRange(new[] { c1, c2 });
            s2.Courses.AddRange(new[] { c1, c3 });
            s3.Courses.Add(c2);

            _context.Students.AddRange(s1, s2, s3);
            _context.Courses.AddRange(c1, c2, c3);

            _context.SaveChanges();

            var grades = new List<Grade>
            {
                new Grade { StudentId = s1.Id, CourseId = c1.Id, Value = 92 },
                new Grade { StudentId = s1.Id, CourseId = c2.Id, Value = 85 },
                new Grade { StudentId = s2.Id, CourseId = c1.Id, Value = 78 },
                new Grade { StudentId = s2.Id, CourseId = c3.Id, Value = 88 },
                new Grade { StudentId = s3.Id, CourseId = c2.Id, Value = 95 },
            };


            _context.Grades.AddRange(grades);
            _context.SaveChanges();
        }


                    // Query 1: Students enrolled in a specific course
        public void GetStudentsInCourse(string courseTitle)
        {
            var students = _context.Students
                .Where(s => s.Courses.Any(c => c.Title == courseTitle))
                .Include(s => s.Courses)
                .ToList();

            Console.WriteLine($"Students enrolled in {courseTitle}:");
            foreach (var s in students)
                Console.WriteLine($"{s.Name}");
            Console.WriteLine();
        }


        // Query 2: Average grades per course
        public void GetAverageGradesPerCourse()
        {
            var averages = _context.Grades
                .Include(g => g.Course)
                .GroupBy(g => g.Course.Title)
                .Select(g => new
                {
                    Course = g.Key,
                    Average = g.Average(x => x.Value)
                })
                .ToList();

            Console.WriteLine("Average grade per course:");
            foreach (var a in averages)
                Console.WriteLine($"{a.Course}: {a.Average:F2}");
            Console.WriteLine();
        }


        // Query 3: Students with highest GPA
        public void GetTopStudentsByGPA()
        {
            var students = _context.Students
                .Include(s => s.Grades)
                .ThenInclude(g => g.Course)
                .AsEnumerable()
                .Select(s =>
                {
                    var pairs = s.Grades.Select(g => new
                    {
                        Grade = g.Value,
                        Credit = g.Course.CreditHours
                    });

                    double totalCredits = pairs.Sum(p => p.Credit);
                    double weightedSum = pairs.Sum(p => ConvertToPoints(p.Grade) * p.Credit);
                    double gpa = totalCredits > 0 ? weightedSum / totalCredits : 0.0;

                    return new { s.Name, GPA = Math.Round(gpa, 2) };
                })
                .OrderByDescending(x => x.GPA)
                .ToList();

            Console.WriteLine("Top Students by GPA:");
            foreach (var s in students)
                Console.WriteLine($"{s.Name}: {s.GPA}");
            Console.WriteLine();
        }


        private double ConvertToPoints(double percent)
        {
            if (percent >= 90) return 4.0;
            if (percent >= 80) return 3.0;
            if (percent >= 70) return 2.0;
            if (percent >= 60) return 1.0;
            return 0.0;
        }


    }


    }

