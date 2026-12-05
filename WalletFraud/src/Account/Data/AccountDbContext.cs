using Account.Models;
using Microsoft.EntityFrameworkCore;

namespace Account.Api.Data;

public class AccountDbContext : DbContext
{
    public AccountDbContext(DbContextOptions<AccountDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Compte> Comptes => Set<Compte>();
    public DbSet<OperationTraitee> OperationsTraitees => Set<OperationTraitee>(); 
    

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Compte>().Property(c => c.Solde).HasPrecision(18, 2);   // 2 chiffres après la virgule

        b.Entity<Compte>()
            .HasOne(c => c.Client)
            .WithMany(c => c.Comptes)
            .HasForeignKey(c => c.ClientId);

        b.Entity<OperationTraitee>().HasKey(o => o.TransactionId);

    }
}