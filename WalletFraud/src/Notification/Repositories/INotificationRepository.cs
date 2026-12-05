using Notification.Dtos;

namespace Notification.Repositories
{
    public interface INotificationRepository
    {
        Task<PagedResult<Models.Notification>> GetPagedByClientAsync(Guid clientId, int page, int pageSize);
        Task<bool> MarquerLueAsync(Guid id, Guid clientId);
    }
}
