using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserAsync(string userName, string hashedPassword);
    }
}
