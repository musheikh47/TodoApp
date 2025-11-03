using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TodoDbContext _db;
        public TaskRepository(TodoDbContext db) => _db = db;

        public async Task<TaskItem> AddAsync(TaskItem entity)
        {
            _db.TaskItems.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(TaskItem entity)
        {
            _db.TaskItems.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int userId, int id)
        {
            return await _db.TaskItems
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId)
        {
            return await _db.TaskItems
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Priority) // High first (enum underlying int)
                .ThenBy(t => t.CreateDate)
                .ToListAsync();
        }

        public async Task UpdateAsync(TaskItem entity)
        {
            _db.TaskItems.Update(entity);
            await _db.SaveChangesAsync();
        }
    }
}