using System.ComponentModel.DataAnnotations;

namespace Account.DTOs;

public record ClientDto(Guid Id, string Nom, string Prenom, string Email);

public class CreateClientDto
{
    [Required] public string Nom { get; set; } = "";
    [Required] public string Prenom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string UserId { get; set; } = "";
}