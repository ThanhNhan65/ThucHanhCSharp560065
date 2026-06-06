using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab02.Models;
namespace Lab02.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAll();
        Task<Student?> GetById(int id);
        Task<int> Create(Student student);
        Task<int> Update(Student student);
        Task<int> Delete(int id);
        Task <IEnumerable <StudentWithCourse>> GetAllWithCourses();
    }
}