namespace Notification.Models
{
    public class Notification
    {
        public Guid Id { get; set; }
        public Guid AlerteId { get; set; }        // sert à l'idempotence
        public Guid TransactionId { get; set; }   // pratique pour le front
        public Guid ClientId { get; set; }        // simple Id, pas de clé étrangère (autre base)
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "Fraude";
        public DateTime Date { get; set; }
        public bool Lue { get; set; }
    }
}
