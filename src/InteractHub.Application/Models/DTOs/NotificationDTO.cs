using InteractHub.Domain.Enums;

namespace InteractHub.Application.Models.DTOs
{
    public class NotificationDTO
    {
        public Guid Id { get; set; }
        public Guid RecipientId { get; set; }
        public Guid? SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string TypeText { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public string? Url { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
    }
}
