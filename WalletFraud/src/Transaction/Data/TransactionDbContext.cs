using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data;

public class TransactionDbContext : DbContext
{
    public TransactionDbContext(DbContextOptions<TransactionDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Transaction>(e =>
        {
            e.ToTable("Transactions");
            e.Property(t => t.Montant).HasPrecision(18, 2);                         // 2 chiffres après la virgule
            e.Property(t => t.Statut).HasConversion<string>().HasMaxLength(20);     // "EnAttente" lisible en base
        });
    }
}
