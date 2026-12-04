namespace Fraud.Entities
{
    public class Regle
    {
        public Guid Id { get; set; }
        public string Nom { get; set; } = "";
        public TypeRegle TypeRegle { get; set; }
        public decimal Seuil { get; set; }
        public int FenetreMinutes { get; set; }   // utilisé seulement pour Rafale
        public bool Active { get; set; } = true;
    }
}
