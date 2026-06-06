using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab02.Models
{
    public class Student
    {
        public required int Id{get; set;}
        public required string Name{get; set;}
        public required string Email{get; set;}
        public required int age{get; set;}
    }
}