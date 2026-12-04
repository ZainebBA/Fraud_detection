using System.ComponentModel.DataAnnotations;

namespace ApiGateway.DTOs;

public class RegisterDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public record AuthResponseDto(string Token, DateTime ExpiresAt, string Email, IList<string> Roles);