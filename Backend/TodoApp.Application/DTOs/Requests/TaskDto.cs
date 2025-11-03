using System;
using System.Text.Json.Serialization;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.Requests
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Detail { get; set; }
        public bool IsCompleted { get; set; }
        public int Priority { get; set; }
    
        public DateTime CreateDate { get; set; }
        public int UserId { get; set; }
    }
}