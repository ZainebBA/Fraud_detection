using Fraud.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fraud.Data
{
    public class FraudDbContext : DbContext
    {
        public FraudDbContext(DbContextOptions<FraudDbContext> o) : base(o) { }//1-l'injection de dépendances
        //ce constructeur reçoit la configuration de la base de données et la transmet à EF Core
        //base() appelle le constructeur de la classe parente

        //2-représentation des tables
        public DbSet<Regle> Regles => Set<Regle>();
        public DbSet<Alerte> Alertes => Set<Alerte>();
        public DbSet<TransactionRecue> TransactionsRecues => Set<TransactionRecue>();
        //3-protected : accessible dans la classe et ses classes dérivées
        protected override void OnModelCreating(ModelBuilder b)
        {
            //4-on indique à EF Core qu'on souhaite configurer l'entité Regle
            b.Entity<Regle>().Property(r => r.Seuil).HasPrecision(15, 2);
            b.Entity<TransactionRecue>().Property(t => t.Montant).HasPrecision(15, 2); //15: 13 avant virgule et 2 apres
            b.Entity<Alerte>().HasOne(a => a.Regle).WithMany().HasForeignKey(a => a.RegleId);
            //HasOne: une alerte est associée à une seule règle
            //WithMany(): une même règle peut être associée à plusieurs alertes
            //RegleId est la clé étrangère dans la table Alertes => une relation One-to-Many (1:N)

            // Règles par défaut (seed) /quelques règles prédéfinies sans devoir les ajouter manuellement
            b.Entity<Regle>().HasData(
                new Regle
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), //Un GUID est un identifiant unique de 128 bits
                    Nom = "Montant maximum",
                    TypeRegle = TypeRegle.MontantMax,
                    Seuil = 10000,
                    Active = true
                },
                new Regle
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Nom = "Rafale",
                    TypeRegle = TypeRegle.Rafale,
                    Seuil = 3,
                    FenetreMinutes = 5,
                    Active = true
                });
        }
    }
}
