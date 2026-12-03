using System.ComponentModel.DataAnnotations;

namespace Account.DTOs;

public record CompteDto(Guid Id, string Numero, decimal Solde, Guid ClientId);

public class CreateCompteDto
{
    [Required] public Guid ClientId { get; set; }
}

public class MontantDto
{
    [Range(0.01, 1000000)] public decimal Montant { get; set; }
}