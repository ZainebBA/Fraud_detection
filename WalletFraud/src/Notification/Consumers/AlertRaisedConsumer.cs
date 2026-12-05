using BuildingBlocks.Contracts;
using MassTransit;
using Notification.Data;
using Microsoft.EntityFrameworkCore;

namespace Notification.Consumers
{
    public class AlertRaisedConsumer : IConsumer<AlertRaised>
    {
        private readonly NotificationDbContext _db;
        private readonly ILogger<AlertRaisedConsumer> _log;

        public AlertRaisedConsumer(NotificationDbContext db, ILogger<AlertRaisedConsumer> log)
        {
            _db = db; _log = log;
        }

        public async Task Consume(ConsumeContext<AlertRaised> context)
        {
            var m = context.Message;

            // Idempotence : une seule notification par alerte
            if (await _db.Notifications.AnyAsync(n => n.AlerteId == m.AlerteId))
            {
                _log.LogWarning("Alerte {Id} déjà notifiée, message ignoré", m.AlerteId);
                return;
            }

            _db.Notifications.Add(new Models.Notification
            {
                Id = Guid.NewGuid(),
                AlerteId = m.AlerteId,
                TransactionId = m.TransactionId,
                ClientId = m.ClientId,
                Message = m.Message,
                Type = "Fraude",
                Date = DateTime.UtcNow,
                Lue = false
            });

            await _db.SaveChangesAsync();
            _log.LogInformation("Notification créée pour le client {ClientId} (alerte {AlerteId})",
                m.ClientId, m.AlerteId);
        }
    }
}
