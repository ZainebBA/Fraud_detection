using Account.Api.Data;
using BuildingBlocks.Contracts;
using MassTransit;
using Account.Models;  
using Microsoft.EntityFrameworkCore;

namespace Account.Consumers
{
    public class TransactionApprovedConsumer : IConsumer<TransactionApproved>
    {
        private readonly AccountDbContext _db;
        private readonly ILogger<TransactionApprovedConsumer> _log;

        public TransactionApprovedConsumer(AccountDbContext db, ILogger<TransactionApprovedConsumer> log)
        {
            _db = db; _log = log;
        }

        public async Task Consume(ConsumeContext<TransactionApproved> context)
        {
            var m = context.Message;

            // Idempotence : déjà appliquée ?
            if (await _db.OperationsTraitees.AnyAsync(o => o.TransactionId == m.TransactionId))
            {
                _log.LogWarning("Transaction {Id} déjà appliquée, message ignoré", m.TransactionId);
                return;
            }

            var source = await _db.Comptes.FindAsync(m.CompteSourceId);
            var dest = await _db.Comptes.FindAsync(m.CompteDestId);

            if (source is null || dest is null)
                throw new InvalidOperationException(
                    $"Compte introuvable pour la transaction {m.TransactionId}");   // retry puis file _error

            if (source.Solde < m.Montant)
            {
                // Cas rare : deux virements simultanés ont vidé le compte entre-temps
                _log.LogWarning("Solde insuffisant pour la transaction {Id}", m.TransactionId);
                return;
            }

            source.Solde -= m.Montant;
            dest.Solde += m.Montant;

            _db.OperationsTraitees.Add(new OperationTraitee
            {
                TransactionId = m.TransactionId,
                Date = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();   // débit + crédit + trace dans UNE transaction SQL
            _log.LogInformation("Transaction {Id} appliquée : {Montant}", m.TransactionId, m.Montant);
        }
    }
}
