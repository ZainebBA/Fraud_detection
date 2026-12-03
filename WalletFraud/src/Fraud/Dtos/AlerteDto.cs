using Fraud.Entities;

namespace Fraud.Dtos
{
    public class AlerteDto
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public Guid RegleId { get; set; }
        public DateTime Date { get; set; }
        public StatutAlerte StatutAlerte { get; set; }
        public string? Commentaire { get; set; }
    }
}
