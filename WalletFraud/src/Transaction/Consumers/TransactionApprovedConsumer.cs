using BuildingBlocks.Contracts;
using MassTransit;
using TransactionService.Data;
using TransactionService.Models;
using TransactionService.Repositories;

namespace TransactionService.Consumers;

// Fraud a approuvé le virement => statut final "Approuvee"
public class TransactionApprovedConsumer : IConsumer<TransactionApproved>
{
    private readonly TransactionDbContext _db;
    private readonly ILogger<TransactionApprovedConsumer> _log;

    public TransactionApprovedConsumer(TransactionDbContext db, ILogger<TransactionApprovedConsumer> log)
    {
        _db = db; _log = log;
    }

    public async Task Consume(ConsumeContext<TransactionApproved> context)
    {
        var t = await _db.Transactions.FindAsync(context.Message.TransactionId);

        if (t is null)
            throw new InvalidOperationException(
                $"Transaction {context.Message.TransactionId} introuvable");   // retry

        // Idempotence : on ne change que si elle est encore en attente
        if (t.Statut != StatutTransaction.EnAttente) return;

        t.Statut = StatutTransaction.Approuvee;
        await _db.SaveChangesAsync();
        _log.LogInformation("Transaction {Id} -> Approuvee", t.Id);
    }
}
