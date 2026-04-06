using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudents();
        Task<Student?> GetStudentById(int id);
        Task AddStudent(StudentCreateRequest request);
        Task UpdateStudent(int id, StudentUpdateRequest request);
        Task DeleteStudent(int id);
    }
}
