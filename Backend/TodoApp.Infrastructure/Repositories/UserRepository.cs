using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TodoDbContext _db;
        public UserRepository(TodoDbContext db) => _db = db;
        public async Task<User?> GetUserAsync(string userName, string hashedPassword)
        {
           return await _db.Users.FirstOrDefaultAsync(x => x.UserName == userName && x.PasswordHash == hashedPassword);
        }
    }
}
