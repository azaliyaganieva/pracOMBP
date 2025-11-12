using pracOMBP.Models;
using System.ComponentModel.DataAnnotations;

namespace pracOMBP.DTO
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? ContactInfo { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public EmployeeRole Role { get; set; } = EmployeeRole.Developer;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public EmployeeDto Employee { get; set; } = new EmployeeDto();
    }
}