using StudentApp.Domain.Entities;

namespace StudentApp.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task AddStudent(Student student);
        Task<List<Student>> GetStudents();
    }
}