using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pracOMBP.Data;
using pracOMBP.Models;

namespace pracOMBP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult> GetEmployees()
        {
            var employees = await _context.Employees
                .Where(e => e.IsActive)
                .Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.Position,
                    e.Email,
                    e.ContactInfo,
                    e.Role,
                    e.IsActive,
                    e.CreatedAt
                })
                .ToListAsync();

            return Ok(employees);
        }

       
        [HttpGet("{id}")]
        public async Task<ActionResult> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Where(e => e.Id == id && e.IsActive)
                .Select(e => new
                {
                    e.Id,
                    e.FirstName,
                    e.LastName,
                    e.Position,
                    e.Email,
                    e.ContactInfo,
                    e.Role,
                    e.IsActive,
                    e.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return NotFound(new { message = "Сотрудник не найден" });
            }

            return Ok(employee);
        }

   
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeRequest request)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || !employee.IsActive)
            {
                return NotFound(new { message = "Сотрудник не найден" });
            }

            if (!string.IsNullOrEmpty(request.FirstName))
                employee.FirstName = request.FirstName;

            if (!string.IsNullOrEmpty(request.LastName))
                employee.LastName = request.LastName;

            if (!string.IsNullOrEmpty(request.Position))
                employee.Position = request.Position;

            if (!string.IsNullOrEmpty(request.ContactInfo))
                employee.ContactInfo = request.ContactInfo;

            if (request.Role.HasValue)
                employee.Role = request.Role.Value;

            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Данные сотрудника обновлены" });
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || !employee.IsActive)
            {
                return NotFound(new { message = "Сотрудник не найден" });
            }

            
            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Сотрудник деактивирован" });
        }

   
        [HttpGet("{id}/tasks")]
        public async Task<ActionResult> GetEmployeeTasks(int id)
        {
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == id && e.IsActive);
            if (!employeeExists)
            {
                return NotFound(new { message = "Сотрудник не найден" });
            }

            var tasks = await _context.Tasks
                .Where(t => t.AssignedToId == id)
                .Include(t => t.Project)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Priority,
                    t.Status,
                    t.Deadline,
                    ProjectName = t.Project.Name
                })
                .ToListAsync();

            return Ok(tasks);
        }
    }

    public class UpdateEmployeeRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Position { get; set; }
        public string? ContactInfo { get; set; }
        public EmployeeRole? Role { get; set; }
    }
}