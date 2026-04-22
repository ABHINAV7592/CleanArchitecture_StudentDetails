using StudentApp.Application.DTOs;
using StudentApp.Application.Interfaces;
using StudentApp.Domain.Entities;

namespace StudentApp.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task AddStudent(StudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email
            };

            await _repo.AddStudent(student);
        }

        public async Task<List<Student>> GetStudents()
        {
            return await _repo.GetStudents();
        }
    }
}