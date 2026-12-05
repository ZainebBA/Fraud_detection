using Fraud.Data;
using Fraud.Entities;
using Fraud.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Contracts;

namespace Fraud.Consumers
{
    public class TransactionCreatedConsumer : IConsumer<TransactionCreated>
    {
        private readonly FraudDbContext _db;
        private readonly FraudEvaluator _evaluator;
        private readonly ILogger<TransactionCreatedConsumer> _log;

        public TransactionCreatedConsumer(FraudDbContext db, FraudEvaluator evaluator,
                                          ILogger<TransactionCreatedConsumer> log)
        {
            _db = db; _evaluator = evaluator; _log = log;
        }

        public async Task Consume(ConsumeContext<TransactionCreated> context)
        {
            var msg = context.Message;

            // Idempotence : message déjà traité
            if (await _db.TransactionsRecues.AnyAsync(t => t.TransactionId == msg.TransactionId))
            {
                _log.LogWarning("Transaction {Id} déjà évaluée, message ignoré", msg.TransactionId);
                return;
            }

            var res = await _evaluator.EvaluerAsync(msg);

            _db.TransactionsRecues.Add(new TransactionRecue
            {
                Id = Guid.NewGuid(),
                TransactionId = msg.TransactionId,
                CompteSourceId = msg.CompteSourceId,
                Montant = msg.Montant,
                Date = msg.Date
            });

            Alerte? alerte = null;
            if (res.Bloque)
            {
                alerte = new Alerte
                {
                    Id = Guid.NewGuid(),
                    TransactionId = msg.TransactionId,
                    RegleId = res.RegleId!.Value,
                    Date = DateTime.UtcNow,
                    StatutAlerte = StatutAlerte.Nouvelle
                };
                _db.Alertes.Add(alerte);
            }

            await _db.SaveChangesAsync();   // une seule sauvegarde

            if (res.Bloque)
            {
                await context.Publish(new TransactionBlocked(msg.TransactionId, res.Motif!));
                await context.Publish(new AlertRaised(alerte!.Id, msg.TransactionId, msg.ClientId,
                    $"Virement de {msg.Montant} bloqué : {res.Motif}"));
                _log.LogInformation("Transaction {Id} BLOQUÉE : {Motif}", msg.TransactionId, res.Motif);
            }
            else
            {
                await context.Publish(new TransactionApproved(
                    msg.TransactionId, msg.CompteSourceId, msg.CompteDestId, msg.Montant));
                _log.LogInformation("Transaction {Id} APPROUVÉE", msg.TransactionId);
            }
        }
    }
}
