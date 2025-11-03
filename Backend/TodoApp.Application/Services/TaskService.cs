using TodoApp.Application.DTOs.Requests;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        public TaskService(ITaskRepository repo) => _repo = repo;

        public async Task<TaskDto> CreateAsync(int userId, TaskCreateRequestDto dto)
        {
            var priority = dto.Priority ?? PriorityLevel.Low;
            var item = new TaskItem(dto.Title, userId, priority, dto.Detail);
            if (dto.IsCompleted == true) item.MarkComplete();

            var created = await _repo.AddAsync(item);
            return Map(created);
        }

        public async Task<bool> DeleteAsync(int userId, int id)
        {
            var existing = await _repo.GetByIdAsync(userId, id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<TaskDto?> GetByIdAsync(int userId, int id)
        {
            var item = await _repo.GetByIdAsync(userId, id);
            return item == null ? null : Map(item);
        }

        public async Task<IEnumerable<TaskDto>> GetByUserIdAsync(int userId)
        {
            var items = await _repo.GetByUserIdAsync(userId);
            return items.Select(Map);
        }

        public async Task<bool> ToggleCompleteAsync(int userId, int id)
        {
            var item = await _repo.GetByIdAsync(userId, id);
            if (item == null) return false;
            item.ToggleComplete();
            await _repo.UpdateAsync(item);
            return true;
        }

        public async Task<bool> UpdateAsync(int userId, int id, TaskUpdateRequestDto dto)
        {
            var item = await _repo.GetByIdAsync(userId, id);
            if (item == null) return false;
            item.Update(dto.Title, dto.Detail, dto.IsCompleted, dto.Priority);
            await _repo.UpdateAsync(item);
            return true;
        }

        private static TaskDto Map(TaskItem t) =>
            new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Detail = t.Detail,
                IsCompleted = t.IsCompleted,
                Priority = (int)t.Priority,
                CreateDate = t.CreateDate,
                UserId = t.UserId
            };
    }

}
