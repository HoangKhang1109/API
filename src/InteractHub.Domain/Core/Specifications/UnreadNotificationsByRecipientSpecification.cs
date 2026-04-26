using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class UnreadNotificationsByRecipientSpecification : BaseSpecification<Notification>
    {
        public UnreadNotificationsByRecipientSpecification(Guid recipientId)
            : base(x => x.RecipientId == recipientId && !x.IsRead)
        {
        }
    }
}
