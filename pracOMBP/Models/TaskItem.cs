using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public TaskPriority Priority { get; set; }

        [Required]
        public TaskStatus Status { get; set; }

        public DateTime? Deadline { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

  
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }


        public virtual Project Project { get; set; }
        public virtual Employee AssignedTo { get; set; }
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public enum TaskPriority
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum TaskStatus
    {
        ToDo,
        InProgress,
        CodeReview,
        Testing,
        Done,
        Cancelled
    }
}