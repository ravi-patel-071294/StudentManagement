using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAll();
        Task<Student?> GetById(int id);
        Task Add(StudentCreateRequest request);
        Task Update(int id, StudentUpdateRequest request);
        Task Delete(int id);
    }
}
