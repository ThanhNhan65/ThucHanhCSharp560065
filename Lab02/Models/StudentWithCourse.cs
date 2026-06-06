using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab02.Models
{
    public class StudentWithCourse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Course > Courses { get; set; } = new();
    }
}