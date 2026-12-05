using Microsoft.EntityFrameworkCore;
namespace Notification.Data
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

        public DbSet<Models.Notification> Notifications => Set<Models.Notification>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Models.Notification>(e =>
            {
                e.HasKey(n => n.Id);
                e.Property(n => n.Message).IsRequired().HasMaxLength(500);
                e.Property(n => n.Type).IsRequired().HasMaxLength(50);

                // Une seule notification par alerte (garantie par la base)
                e.HasIndex(n => n.AlerteId).IsUnique();

                // Accélère la requête "mes notifications, les plus récentes d'abord"
                e.HasIndex(n => new { n.ClientId, n.Date });
            });
        }
    }
}
