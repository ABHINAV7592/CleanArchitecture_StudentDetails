using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.DTOs;
using StudentApp.Application.Interfaces;

namespace StudentApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentDto dto)
        {
            await _service.AddStudent(dto);
            return Ok("Student Added Successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _service.GetStudents();
            return Ok(students);
        }
    }
}