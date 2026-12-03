using Account.Models;

namespace Account.Models;

public class Compte
{
    public Guid Id { get; set; }
    public string Numero { get; set; } = "";
    public decimal Solde { get; set; }

    public Guid ClientId { get; set; }   // clé étrangère : à quel client appartient ce compte
    public Client? Client { get; set; }
}