using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pracOMBP.Data;
using pracOMBP.Models;

namespace pracOMBP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("/api/tasks/{taskId}/comments")]
        public async Task<ActionResult> GetTaskComments(int taskId)
        {
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists)
            {
                return NotFound(new { message = "Задача не найдена" });
            }

            var comments = await _context.Comments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.Author)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new
                {
                    c.Id,
                    c.Content,
                    c.CreatedAt,
                    c.UpdatedAt,
                    AuthorName = $"{c.Author.FirstName} {c.Author.LastName}"
                })
                .ToListAsync();

            return Ok(comments);
        }

    
        [HttpPost("/api/tasks/{taskId}/comments")]
        public async Task<ActionResult> CreateComment(int taskId, CreateCommentRequest request)
        {
            var taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskId);
            if (!taskExists)
            {
                return NotFound(new { message = "Задача не найдена" });
            }

  
            var currentUserId = 1; 

            var comment = new Comment
            {
                Content = request.Content,
                TaskId = taskId,
                AuthorId = currentUserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Комментарий добавлен", commentId = comment.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, UpdateCommentRequest request)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound(new { message = "Комментарий не найден" });
            }

            
            var currentUserId = 1; 

            if (comment.AuthorId != currentUserId)
            {
                return Forbid();
            }

            comment.Content = request.Content;
            comment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Комментарий обновлен" });
        }

   
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
            {
                return NotFound(new { message = "Комментарий не найден" });
            }

            var currentUserId = 1; 
            var isAdmin = true; 

            if (comment.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Комментарий удален" });
        }
    }

    public class CreateCommentRequest
    {
        public string Content { get; set; } = string.Empty;
    }

    public class UpdateCommentRequest
    {
        public string Content { get; set; } = string.Empty;
    }
}