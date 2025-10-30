using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDatabase.Models
{
    internal class Student
    {

        public int Id { get; set; }
        public string Name { get; set; }

        //Implementing Navigation Properties
        public List<Course> Courses { get; set; }
        = new List<Course>();
  

        public List<Grade> Grades { get; set; } = new List<Grade>();

    }


}
