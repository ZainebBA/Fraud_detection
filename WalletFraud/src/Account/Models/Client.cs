using System.Numerics;

namespace Account.Models;

public class Client
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = "";   
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Email { get; set; } = "";

    public List<Compte> Comptes { get; set; } = new();   
}