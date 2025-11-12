using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

  
        public int TaskId { get; set; }
        public int AuthorId { get; set; }

        
        public virtual TaskItem Task { get; set; }
        public virtual Employee Author { get; set; }
    }
}