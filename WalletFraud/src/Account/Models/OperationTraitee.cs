namespace Account.Models
{
    public class OperationTraitee
    {
        public Guid TransactionId { get; set; }   // clé primaire
        public DateTime Date { get; set; }
    }
}
