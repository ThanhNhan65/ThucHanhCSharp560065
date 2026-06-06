using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab02.Models;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
namespace Lab02.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _ConnStr;

        public StudentRepository(IConfiguration config)
        {
            _ConnStr = config.GetConnectionString("DefaultConnection")!;
        }

        private  IDbConnection newConnection() => new SqlConnection(_ConnStr);
        public async Task<IEnumerable<Student>> GetAll()
        {
            using var db = newConnection();
            return await db.QueryAsync<Student>("SELECT * FROM Students");
        }
        public async Task<Student?> GetById(int id)
        {
            using var db = newConnection();
            return await db.QuerySingleOrDefaultAsync<Student>("SELECT * FROM Students WHERE Id = @Id", new { Id = id});
        }
        public async Task<int> Create(Student student)
        {
            using var db = newConnection();
            return await db.ExecuteAsync("INSERT INTO Students (Name, Email , Age) VALUES (@Name, @Email , @Age)", student);
        }
        public async Task<int> Update(Student student)
        {
            using var db = newConnection();
            return await db.ExecuteAsync("UPDATE Students SET Name=@Name, Email=@Email , Age=@Age WHERE Id=@Id", student);
        }
        public async Task<int> Delete(int id)
        {
            using var db = newConnection();
            return await db.ExecuteAsync("DELETE FROM Students WHERE Id=@Id", new  {Id = id});
        }

        public async Task<IEnumerable <StudentWithCourse>> GetAllWithCourses()
        {
            var sql = @"
                        SELECT s.Id, s.Name, s.Email , c.Id, c.CourseName
                        FROM Students s
                        JOIN StudentCourses sc ON s.Id = sc.StudentId
                        JOIN Courses c ON sc.CourseId = c.Id
                        ORDER BY s.Id";
            using var db = newConnection();
            var dict = new Dictionary <int, StudentWithCourse>();

            await db.QueryAsync <StudentWithCourse , Course , StudentWithCourse>(sql,(student , course) =>
                {
                    if (!dict.TryGetValue(student.Id, out var existing))
                    {
                        existing = student;
                        dict[student.Id] = existing;
                    }
                    existing.Courses.Add(course);
                    return existing;
                },
                splitOn: "Id" 
            );

            return dict.Values;
        }

    }
}
