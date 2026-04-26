using InteractHub.Application.Models.Responses;
using InteractHub.Domain.Enums;

namespace InteractHub.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationAsync(
            Guid recipientId,
            Guid? senderId,
            NotificationType type,
            string message,
            string? url = null);

        Task<bool> MarkAsReadAsync(Guid currentUserId, Guid notificationId);
        Task<int> MarkAllAsReadAsync(Guid currentUserId);
        Task<GetNotificationsRes> GetMyNotificationsAsync(Guid currentUserId, int pageNumber, int pageSize);
        Task<GetUnreadNotificationCountRes> GetUnreadCountAsync(Guid currentUserId);
    }
}
