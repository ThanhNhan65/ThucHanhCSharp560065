using System;
using Microsoft.AspNetCore.Mvc;
using UsersApp.Api.Models;
using UsersApp.Api.Services;

namespace UsersApp.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _userService;
        public UsersController(UsersService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public IActionResult GetUsers()
        {
            var user = _userService.GetUsers();
            return Ok(user);
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(long id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                return Ok(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] User user)
        {
            try
            {
                var save = _userService.AddUser(user);
                return CreatedAtAction(nameof(GetUserById),new {id = save.Id}, save);
            }
            catch (ArgumentException)
            {
                return BadRequest("Name cannot be empty");
            }
        }
    }
}