using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class NotificationsCountByRecipientSpecification : BaseSpecification<Notification>
    {
        public NotificationsCountByRecipientSpecification(Guid recipientId)
            : base(x => x.RecipientId == recipientId)
        {
        }
    }
}
