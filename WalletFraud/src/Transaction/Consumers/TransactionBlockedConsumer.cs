using BuildingBlocks.Contracts;
using MassTransit;
using TransactionService.Models;
using TransactionService.Repositories;

namespace TransactionService.Consumers;

// Fraud a bloqué le virement => statut final "Bloquee" + motif
public class TransactionBlockedConsumer : IConsumer<TransactionBlocked>
{
    private readonly IRepository<Transaction> _repo;
    public TransactionBlockedConsumer(IRepository<Transaction> repo) => _repo = repo;

    public async Task Consume(ConsumeContext<TransactionBlocked> context)
    {
        var t = await _repo.GetByIdAsync(context.Message.TransactionId);

        // Idempotence
        if (t is null || t.Statut != StatutTransaction.EnAttente) return;

        t.Statut = StatutTransaction.Bloquee;
        t.MotifBlocage = context.Message.Motif;
        await _repo.SaveChangesAsync();
    }
}
