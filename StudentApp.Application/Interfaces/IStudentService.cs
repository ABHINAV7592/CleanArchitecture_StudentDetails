using StudentApp.Application.DTOs;
using StudentApp.Domain.Entities;

namespace StudentApp.Application.Interfaces
{
    public interface IStudentService
    {
        Task AddStudent(StudentDto dto);
        Task<List<Student>> GetStudents();
    }
}