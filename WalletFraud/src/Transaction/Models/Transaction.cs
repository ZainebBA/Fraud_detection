namespace TransactionService.Models;

public class TransactionEntity
{
    public Guid Id { get; set; }

    // Simples Id : les comptes sont dans la base du service Account (pas de clé étrangère entre bases)
    public Guid CompteSourceId { get; set; }
    public Guid CompteDestId { get; set; }

    public decimal Montant { get; set; }
    public StatutTransaction Statut { get; set; } = StatutTransaction.EnAttente;
    public DateTime DateCreation { get; set; }
    public string? MotifBlocage { get; set; }
}
