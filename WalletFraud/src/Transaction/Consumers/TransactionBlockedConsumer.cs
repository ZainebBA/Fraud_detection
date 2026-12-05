using BuildingBlocks.Contracts;
using MassTransit;
using TransactionService.Data;
using TransactionService.Models;
using TransactionService.Repositories;

namespace TransactionService.Consumers;

// Fraud a bloqué le virement => statut final "Bloquee" + motif
public class TransactionBlockedConsumer : IConsumer<TransactionBlocked>
{
    private readonly TransactionDbContext _db;
    private readonly ILogger<TransactionBlockedConsumer> _log;

    public TransactionBlockedConsumer(TransactionDbContext db, ILogger<TransactionBlockedConsumer> log)
    {
        _db = db; _log = log;
    }

    public async Task Consume(ConsumeContext<TransactionBlocked> context)
    {
        var t = await _db.Transactions.FindAsync(context.Message.TransactionId);

        if (t is null)
            throw new InvalidOperationException(
                $"Transaction {context.Message.TransactionId} introuvable");

        if (t.Statut != StatutTransaction.EnAttente) return;   // idempotence

        t.Statut = StatutTransaction.Bloquee;
        t.MotifBlocage = context.Message.Motif;
        await _db.SaveChangesAsync();
        _log.LogInformation("Transaction {Id} -> Bloquee ({Motif})", t.Id, t.MotifBlocage);
    }
}
