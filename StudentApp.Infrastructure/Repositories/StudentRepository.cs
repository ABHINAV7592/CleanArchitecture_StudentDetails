using Microsoft.EntityFrameworkCore;
using StudentApp.Application.Interfaces;
using StudentApp.Domain.Entities;
using StudentApp.Infrastructure.Data;

namespace StudentApp.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddStudent(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Student>> GetStudents()
        {
            return await _context.Students.ToListAsync();
        }
    }
}