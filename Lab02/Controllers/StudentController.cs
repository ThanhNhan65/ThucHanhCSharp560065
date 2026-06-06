using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Lab02.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Lab02.Models;

namespace Lab02.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _stud;

        public StudentController(IStudentRepository stud)
        {
            _stud = stud;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _stud.GetAll());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var student = await _stud.GetById(id);
            return student is null ? NotFound() : Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Student student)
        {
            await _stud.Create(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Student student)
        {
            await _stud.Update(student);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _stud.Delete(id);
            return NoContent();
        }

        [HttpGet("course")]
        public async Task<IActionResult> GetAllWithCourses() => Ok(await _stud.GetAllWithCourses());
    }
}