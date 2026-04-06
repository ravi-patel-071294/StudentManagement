using Microsoft.EntityFrameworkCore;
using StudentManagement.API.Data;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;

namespace StudentManagement.API.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly StudentManagentDbContext _context;

        public AuthRepository(StudentManagentDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == username);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
