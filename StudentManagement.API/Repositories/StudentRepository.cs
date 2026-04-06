using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Exceptions;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;

namespace StudentManagement.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentManagentDbContext _context;
        private readonly ILogger<StudentRepository> _logger;

        public StudentRepository(StudentManagentDbContext context, ILogger<StudentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetById(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task Add(StudentCreateRequest request)
        {
            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                Age = request.Age,
                Course = request.Course
            };

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Student added: {Name}", student.Name);
        }

        public async Task Update(int id, StudentUpdateRequest request)
        {
            var existing = await _context.Students.FindAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Student not found for update {Id}", id);
                throw new NotFoundException($"Student with ID {id} not found.");
            }

            existing.Name = request.Name;
            existing.Email = request.Email;
            existing.Age = request.Age;
            existing.Course = request.Course;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Student updated: {Id}", id);
        }

        public async Task Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Student not found for deleting {Id}", id);
                throw new NotFoundException($"Student with ID {id} not found.");
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Student deleted: {Id}", id);
        }
    }
}
