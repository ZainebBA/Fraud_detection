using System.ComponentModel.DataAnnotations;

namespace TransactionService.DTOs
{
    public record CompteDto(
       Guid Id,
       string Numero,
       decimal Solde,
       Guid ClientId
   );

    // DTO utilisé lors de la création d'un virement
    public class CreateTransactionDto
    {
        [Required]
        public Guid CompteSourceId { get; set; }

        [Required]
        public Guid CompteDestId { get; set; }

        [Range(0.01, 1_000_000_000)]
        public decimal Montant { get; set; }
    }

    // DTO retourné par l'API Transaction
    public record TransactionDto(
        Guid Id,
        Guid CompteSourceId,
        Guid CompteDestId,
        decimal Montant,
        string Statut,
        DateTime DateCreation,
        string? MotifBlocage
    );
}
