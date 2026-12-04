namespace Fraud.Entities
{
    public class Alerte
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }   // simple Id (autre service)
        public Guid RegleId { get; set; }         // vraie clé étrangère
        public Regle? Regle { get; set; }
        public DateTime Date { get; set; }
        public StatutAlerte StatutAlerte { get; set; } = StatutAlerte.Nouvelle;
        public string? Commentaire { get; set; }
    }
}
