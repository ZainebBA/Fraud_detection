using Fraud.Data;
using Fraud.Entities;

namespace Fraud.Services
{
    public class FraudEvaluator
    {
        private readonly FraudDbContext _db;
        public FraudEvaluator(FraudDbContext db) => _db = db;

       /* public async Task<(bool Bloque, Regle? Regle, string? Motif)> EvaluerAsync(TransactionCreated t)
        {
            var regles = await _db.Regles.Where(r => r.Active).ToListAsync();

            foreach (var r in regles)
            {
                if (r.Type == TypeRegle.MontantMax && t.Montant > r.Seuil)
                    return (true, r, $"Montant {t.Montant} supérieur à {r.Seuil}");

                if (r.Type == TypeRegle.Rafale)
                {
                    var depuis = t.Date.AddMinutes(-r.FenetreMinutes);
                    var nb = await _db.TransactionsRecues
                        .CountAsync(x => x.CompteSourceId == t.CompteSourceId && x.Date >= depuis);
                    if (nb >= r.Seuil)
                        return (true, r, $"{nb + 1} virements en {r.FenetreMinutes} minutes");
                }
            }
            return (false, null, null);
        }*/
    }
}
