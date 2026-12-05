using Fraud.Data;
using Fraud.Entities;
using BuildingBlocks.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Fraud.Services
{
    public record ResultatEvaluation(bool Bloque, Guid? RegleId, string? Motif);

    public class FraudEvaluator
    {
        private readonly FraudDbContext _db;
        public FraudEvaluator(FraudDbContext db) => _db = db;

        public async Task<ResultatEvaluation> EvaluerAsync(TransactionCreated msg)
        {
            var regles = await _db.Regles.Where(r => r.Active).ToListAsync();
            foreach (var r in regles)
            {
                if (r.TypeRegle == TypeRegle.MontantMax && msg.Montant > r.Seuil)
                    return new(true, r.Id, $"Montant {msg.Montant} supérieur au maximum autorisé ({r.Seuil})");

                if (r.TypeRegle == TypeRegle.Rafale)
                {
                    var depuis = msg.Date.AddMinutes(-r.FenetreMinutes);
                    var nb = await _db.TransactionsRecues.CountAsync(t =>
                        t.CompteSourceId == msg.CompteSourceId && t.Date >= depuis
                        && t.TransactionId != msg.TransactionId);
                    if (nb >= (int)r.Seuil)
                        return new(true, r.Id, $"{nb + 1} virements en {r.FenetreMinutes} min depuis le même compte");
                }
            }
            return new(false, null, null);
        }
    }
}
