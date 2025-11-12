using pracOMBP.Models;

namespace pracOMBP.DTO
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Models.TaskPriority Priority { get; set; }
        public Models.TaskStatus Status { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
    }

    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Models.TaskPriority Priority { get; set; } = Models.TaskPriority.Medium;
        public Models.TaskStatus Status { get; set; } = Models.TaskStatus.ToDo;
        public DateTime? Deadline { get; set; }
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
    }

    public class UpdateTaskRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Models.TaskPriority? Priority { get; set; }
        public Models.TaskStatus? Status { get; set; }
        public DateTime? Deadline { get; set; }
        public int? ProjectId { get; set; }
        public int? AssignedToId { get; set; }
    }
}