using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pracOMBP.Data;
using pracOMBP.Models;
using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetProjects()
        {
            var projects = await _context.Projects.ToListAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound(new { message = "Проект не найден" });
            }
            return Ok(project);
        }

        [HttpPost]
        public async Task<ActionResult> CreateProject(CreateProjectRequest request)
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                Deadline = request.Deadline,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Проект создан", projectId = project.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectRequest request)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound(new { message = "Проект не найден" });
            }

            if (!string.IsNullOrEmpty(request.Name))
                project.Name = request.Name;

            if (request.Description != null)
                project.Description = request.Description;

            if (request.StartDate.HasValue)
                project.StartDate = request.StartDate.Value;

            if (request.Deadline.HasValue)
                project.Deadline = request.Deadline;

            if (request.Status.HasValue)
                project.Status = request.Status.Value;

            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Проект обновлен" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound(new { message = "Проект не найден" });
            }

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Проект удален" });
        }

   
        [HttpGet("{id}/tasks")]
        public async Task<ActionResult> GetProjectTasks(int id)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == id);
            if (!projectExists)
            {
                return NotFound(new { message = "Проект не найден" });
            }

            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == id)
                .Include(t => t.AssignedTo)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Priority,
                    t.Status,
                    t.Deadline,
                    AssignedToName = t.AssignedTo != null ? $"{t.AssignedTo.FirstName} {t.AssignedTo.LastName}" : "Не назначена"
                })
                .ToListAsync();

            return Ok(tasks);
        }


        [HttpGet("{id}/stats")]
        public async Task<ActionResult> GetProjectStats(int id)
        {
            var projectExists = await _context.Projects.AnyAsync(p => p.Id == id);
            if (!projectExists)
            {
                return NotFound(new { message = "Проект не найден" });
            }

            var tasks = await _context.Tasks
                .Where(t => t.ProjectId == id)
                .ToListAsync();

            var stats = new
            {
                TotalTasks = tasks.Count,
                CompletedTasks = tasks.Count(t => t.Status == Models.TaskStatus.Done),
                OverdueTasks = tasks.Count(t => t.Deadline.HasValue && t.Deadline < DateTime.UtcNow && t.Status != Models.TaskStatus.Done),
                InProgressTasks = tasks.Count(t => t.Status == Models.TaskStatus.InProgress || t.Status == Models.TaskStatus.CodeReview || t.Status == Models.TaskStatus.Testing)
            };

            return Ok(stats);
        }
    }

    public class CreateProjectRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? Deadline { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    }

    public class UpdateProjectRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? Deadline { get; set; }
        public ProjectStatus? Status { get; set; }
    }
}