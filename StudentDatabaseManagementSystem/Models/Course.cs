using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentDatabase.Models
{
    internal class Course
    {
public int Id { get; set; }
        public string Title {  get; set; }
        public int CreditHours {  get; set; }

        //Navigation Properties
        public List<Student> Students { get;set; }
        public List<Grade> Grades { get; set; }

    }
}
