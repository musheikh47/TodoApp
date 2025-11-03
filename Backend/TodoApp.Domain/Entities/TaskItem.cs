using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Exceptions;

namespace TodoApp.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Detail { get;  set; }
        public bool IsCompleted { get;  set; }
        public PriorityLevel Priority { get;  set; }
        public DateTime CreateDate { get;  set; }
        public int UserId { get;  set; }

        // EF Core needs a parameterless ctor (can be protected)
        protected TaskItem() { }

        public TaskItem(string title, int userId, PriorityLevel priority = PriorityLevel.Low, string? detail = null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required");
            if (userId == 0) throw new DomainException("UserId is required");

            Title = title.Trim();
            UserId = userId;
            Priority = priority;
            Detail = detail;
            IsCompleted = false;
            CreateDate = DateTime.UtcNow;
        }

        public void Update(string title, string? detail, bool isCompleted, PriorityLevel priority)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required");
            Title = title.Trim();
            Detail = detail;
            IsCompleted = isCompleted;
            Priority = priority;
        }

        public void ToggleComplete() => IsCompleted = !IsCompleted;

        public void MarkComplete() => IsCompleted = true;

        public void MarkIncomplete() => IsCompleted = false;
    }

}
