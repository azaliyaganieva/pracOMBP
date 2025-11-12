using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pracOMBP.Data;
using pracOMBP.Models;
using System.ComponentModel.DataAnnotations;

namespace pracOMBP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterRequest request)
        {
            if (await _context.Employees.AnyAsync(e => e.Email == request.Email))
            {
                return BadRequest(new { message = "Email уже существует" });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var employee = new Employee
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Position = request.Position,
                Email = request.Email,
                ContactInfo = request.ContactInfo,
                PasswordHash = passwordHash,
                Role = request.Role,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Пользователь успешно зарегистрирован", userId = employee.Id });
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginRequest request)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == request.Email && e.IsActive);

            if (employee == null || !BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
            {
                return Unauthorized(new { message = "Неверный email или пароль" });
            }

            return Ok(new
            {
                Token = "test-token-for-now",
                Employee = new
                {
                    Id = employee.Id,
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    Email = employee.Email,
                    Role = employee.Role
                }
            });
        }
    }

    public class LoginRequest
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Position { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string ContactInfo { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public EmployeeRole Role { get; set; } = EmployeeRole.Developer;
    }
}