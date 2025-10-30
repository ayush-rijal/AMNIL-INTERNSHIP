using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDatabase.Models
{
    internal class Grade
    {
        public int Id { get; set; }
        public double Value { get; set; }

        //Foreign keys
        public int StudentId {  get; set; }
        public int CourseId {  get; set; }

        //Navigation Properties
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
