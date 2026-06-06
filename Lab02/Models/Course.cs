using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab02.Models
{
    public class Course
    {
        public int Id { get; set; }
        public required string CourseName { get; set; }
    }
}