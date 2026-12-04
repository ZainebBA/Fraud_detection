using BuildingBlocks.Contracts;
using MassTransit;
using TransactionService.Models;
using TransactionService.Repositories;

namespace TransactionService.Consumers;

// Fraud a approuvé le virement => statut final "Approuvee"
public class TransactionApprovedConsumer : IConsumer<TransactionApproved>
{
    private readonly IRepository<Transaction> _repo;
    public TransactionApprovedConsumer(IRepository<Transaction> repo) => _repo = repo;

    public async Task Consume(ConsumeContext<TransactionApproved> context)
    {
        var t = await _repo.GetByIdAsync(context.Message.TransactionId);

        // Idempotence : si introuvable ou déjà traité, on ignore le message
        if (t is null || t.Statut != StatutTransaction.EnAttente) return;

        t.Statut = StatutTransaction.Approuvee;
        await _repo.SaveChangesAsync();
    }
}
