using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
        Task<TaskItem?> GetByIdAsync(int userId, int id);
        Task<TaskItem> AddAsync(TaskItem entity);
        Task UpdateAsync(TaskItem entity);
        Task DeleteAsync(TaskItem entity);
    }
}
