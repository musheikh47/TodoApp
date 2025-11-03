using TodoApp.Application.DTOs.Requests;

namespace TodoApp.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetByUserIdAsync(int userId);
        Task<TaskDto?> GetByIdAsync(int userId, int id);
        Task<TaskDto> CreateAsync(int userId, TaskCreateRequestDto dto);
        Task<bool> UpdateAsync(int userId, int id, TaskUpdateRequestDto dto);
        Task<bool> DeleteAsync(int userId, int id);
        Task<bool> ToggleCompleteAsync(int userId, int id);
    }


}
