using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100)]
        public string Position { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string ContactInfo { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public EmployeeRole Role { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public enum EmployeeRole
    {
        Administrator,
        ProjectManager,
        Developer
    }
}