using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class NotificationByIdAndRecipientSpecification : BaseSpecification<Notification>
    {
        public NotificationByIdAndRecipientSpecification(Guid notificationId, Guid recipientId)
            : base(x => x.Id == notificationId && x.RecipientId == recipientId)
        {
        }
    }
}
