namespace Fraud.Entities
{
    public class TransactionRecue
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public Guid CompteSourceId { get; set; }
        public decimal Montant { get; set; }
        public DateTime Date { get; set; }
    }
}
