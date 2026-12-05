namespace Notification.Dtos
{
   public record NotificationDto(Guid Id, Guid TransactionId, string Message, string Type, DateTime Date, bool Lue);
}
