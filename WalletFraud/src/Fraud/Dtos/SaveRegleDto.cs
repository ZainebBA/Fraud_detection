using Fraud.Entities;

namespace Fraud.Dtos
{
    public class SaveRegleDto
    {
        public string Nom { get; set; } = "";
        public TypeRegle TypeRegle { get; set; }
        public decimal Seuil { get; set; }
        public int FenetreMinutes { get; set; }
        public bool Active { get; set; } = true;
    }
}
