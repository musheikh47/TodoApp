using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.Requests
{
    public class TaskCreateRequestDto
    {
        public string Title { get; set; } = null!;
        public string? Detail { get; set; }
        public PriorityLevel? Priority { get; set; }
        public bool? IsCompleted { get; set; }
    }
}