using StudentManagement.API.DTOs;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;
using StudentManagement.API.Services.Interfaces;

namespace StudentManagement.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repo, ILogger<StudentService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            _logger.LogInformation("Fetching all students");
            return await _repo.GetAll();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            _logger.LogInformation("Fetching student {Id}", id);
            return await _repo.GetById(id);
        }

        public async Task AddStudent(StudentCreateRequest request)
        {
            _logger.LogInformation("Adding new student: {Name}", request.Name);
            await _repo.Add(request);
        }

        public async Task UpdateStudent(int id, StudentUpdateRequest request)
        {
            _logger.LogInformation("Updating student: {Id}", id);
            await _repo.Update(id, request);
        }

        public async Task DeleteStudent(int id)
        {
            _logger.LogInformation("Deleting student with id {Id}", id);
            await _repo.Delete(id);
        }
    }
}
