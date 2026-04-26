using InteractHub.Domain.Core.Models;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid RecipientId { get; set; }
        public Guid? SenderId { get; set; }
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public string? Url { get; set; }
        public DateTimeOffset CreatedOn { get; set; }

        public ApplicationUser Recipient { get; set; } = null!;
        public ApplicationUser? Sender { get; set; }
    }
}
