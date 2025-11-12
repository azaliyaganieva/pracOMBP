using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pracOMBP.Data;
using pracOMBP.Models;
using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

  
        [HttpGet]
        public async Task<ActionResult> GetTasks(
            [FromQuery] Models.TaskStatus? status,
            [FromQuery] Models.TaskPriority? priority,
            [FromQuery] int? assigneeId)
        {
            var query = _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .AsQueryable();


            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            if (assigneeId.HasValue)
                query = query.Where(t => t.AssignedToId == assigneeId.Value);

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Priority,
                    t.Status,
                    t.Deadline,
                    ProjectName = t.Project.Name,
                    AssignedToName = t.AssignedTo != null ? $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}" : "Не назначена"
                })
                .ToListAsync();

            return Ok(tasks);
        }

  
        [HttpGet("{id}")]
        public async Task<ActionResult> GetTask(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound(new { message = "Задача не найдена" });
            }

            var taskDto = new
            {
                task.Id,
                task.Title,
                task.Description,
                task.Priority,
                task.Status,
                task.Deadline,
                task.CreatedAt,
                ProjectId = task.ProjectId,
                ProjectName = task.Project.Name,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo != null ? $"{task.AssignedTo.FirstName} {task.AssignedTo.LastName}" : null
            };

            return Ok(taskDto);
        }


        [HttpPost]
        public async Task<ActionResult> CreateTask(CreateTaskRequest request)
        {
    
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == request.ProjectId);
            if (!projectExists)
            {
                return BadRequest(new { message = "Проект не найден" });
            }

          
            if (request.AssignedToId.HasValue)
            {
                var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.AssignedToId.Value && e.IsActive);
                if (!employeeExists)
                {
                    return BadRequest(new { message = "Исполнитель не найден или неактивен" });
                }
            }

            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = request.Status,
                Deadline = request.Deadline,
                ProjectId = request.ProjectId,
                AssignedToId = request.AssignedToId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Задача создана", taskId = task.Id });
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Задача не найдена" });
            }

            if (!string.IsNullOrEmpty(request.Title))
                task.Title = request.Title;

            if (request.Description != null)
                task.Description = request.Description;

            if (request.Priority.HasValue)
                task.Priority = request.Priority.Value;

            if (request.Status.HasValue)
                task.Status = request.Status.Value;

            if (request.Deadline.HasValue)
                task.Deadline = request.Deadline;

            if (request.ProjectId.HasValue)
            {
                var projectExists = await _context.Projects.AnyAsync(p => p.Id == request.ProjectId.Value);
                if (!projectExists)
                {
                    return BadRequest(new { message = "Проект не найден" });
                }
                task.ProjectId = request.ProjectId.Value;
            }

            if (request.AssignedToId.HasValue)
            {
                var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.AssignedToId.Value && e.IsActive);
                if (!employeeExists)
                {
                    return BadRequest(new { message = "Исполнитель не найден или неактивен" });
                }
                task.AssignedToId = request.AssignedToId.Value;
            }

            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Задача обновлена" });
        }

    
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Задача не найдена" });
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Задача удалена" });
        }

        
        [HttpGet("search")]
        public async Task<ActionResult> SearchTasks([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest(new { message = "Поисковый запрос не может быть пустым" });
            }

            var tasks = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Where(t => t.Title.Contains(query) || t.Description.Contains(query))
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Priority,
                    t.Status,
                    t.Deadline,
                    ProjectName = t.Project.Name,
                    AssignedToName = t.AssignedTo != null ? $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}" : "Не назначена"
                })
                .ToListAsync();

            return Ok(tasks);
        }
    }

    public class CreateTaskRequest
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Models.TaskPriority Priority { get; set; } = Models.TaskPriority.Medium;
        public Models.TaskStatus Status { get; set; } = Models.TaskStatus.ToDo;
        public DateTime? Deadline { get; set; }
        [Required]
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