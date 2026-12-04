using Fraud.Entities;

namespace Fraud.Dtos
{
    public class RegleDto
    {
        public Guid Id { get; set; }
        public string Nom { get; set; } = "";
        public TypeRegle TypeRegle { get; set; }
        public decimal Seuil { get; set; }
        public int FenetreMinutes { get; set; }
        public bool Active { get; set; }
    }
}
