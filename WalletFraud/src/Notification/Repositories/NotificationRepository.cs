using Microsoft.EntityFrameworkCore;
using Notification.Data;
using Notification.Dtos;

namespace Notification.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _db;
    public NotificationRepository(NotificationDbContext db) => _db = db;

    public async Task<PagedResult<Models.Notification>> GetPagedByClientAsync(Guid clientId, int page, int pageSize)
    {
        var query = _db.Notifications.AsNoTracking()
            .Where(n => n.ClientId == clientId)
            .OrderByDescending(n => n.Date);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Models.Notification>(items, page, pageSize, total);
    }

    public async Task<bool> MarquerLueAsync(Guid id, Guid clientId)
    {
        // Le filtre sur ClientId empêche de marquer la notification d'un autre client
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.ClientId == clientId);
        if (n is null) return false;
        n.Lue = true;
        await _db.SaveChangesAsync();
        return true;
    }
}