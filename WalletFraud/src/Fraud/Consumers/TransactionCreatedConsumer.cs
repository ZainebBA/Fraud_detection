using Fraud.Data;
using Fraud.Entities;
using Fraud.Services;
using MassTransit;

namespace Fraud.Consumers
{
    public class TransactionCreatedConsumer //: IConsumer<TransactionCreated>
    {
        private readonly FraudDbContext _db;
        private readonly FraudEvaluator _evaluator;

        public TransactionCreatedConsumer(FraudDbContext db, FraudEvaluator evaluator)
        { _db = db; _evaluator = evaluator; }

        /*public async Task Consume(ConsumeContext<TransactionCreated> context)
        {
            var msg = context.Message;

            // Idempotence : si on a déjà traité ce message, on ignore
            if (await _db.TransactionsRecues.AnyAsync(x => x.TransactionId == msg.TransactionId))
                return;

            // 1. Évaluer AVANT d'enregistrer (sinon la transaction se compte elle-même dans la rafale)
            var (bloque, regle, motif) = await _evaluator.EvaluerAsync(msg);

            // 2. Enregistrer la transaction reçue
            _db.TransactionsRecues.Add(new TransactionRecue
            {
                Id = Guid.NewGuid(),
                TransactionId = msg.TransactionId,
                CompteSourceId = msg.CompteSourceId,
                Montant = msg.Montant,
                Date = msg.Date
            });

            if (bloque)
            {
                // 3a. Créer l'alerte
                var alerte = new Alerte
                {
                    Id = Guid.NewGuid(),
                    TransactionId = msg.TransactionId,
                    RegleId = regle!.Id,
                    Date = DateTime.UtcNow,
                    StatutAlerte = StatutAlerte.Nouvelle
                };
                _db.Alertes.Add(alerte);
                await _db.SaveChangesAsync();

                await context.Publish(new TransactionBlocked(msg.TransactionId, motif!));
                await context.Publish(new AlertRaised(alerte.Id, msg.TransactionId, msg.ClientId,
                    $"Virement suspect : {motif}"));
            }
            else
            {
                // 3b. Tout va bien
                await _db.SaveChangesAsync();
                await context.Publish(new TransactionApproved(
                    msg.TransactionId, msg.CompteSourceId, msg.CompteDestId, msg.Montant));
            }
        }*/
    }
}
