using System.ComponentModel.DataAnnotations;
using TransactionService.Models;

namespace TransactionService.DTOs;

public record TransactionDto(
    Guid Id,
    Guid CompteSourceId,
    Guid CompteDestId,
    decimal Montant,
    StatutTransaction Statut,
    DateTime DateCreation,
    string? MotifBlocage);

public class CreateTransactionDto
{
    [Required] public Guid CompteSourceId { get; set; }
    [Required] public Guid CompteDestId { get; set; }
    [Range(0.01, 1000000)] public decimal Montant { get; set; }
}

// Réponse du service Account (GET /api/comptes/{id}) : on ne garde que ce dont on a besoin
public record CompteDto(Guid Id, string Numero, decimal Solde, Guid ClientId);
