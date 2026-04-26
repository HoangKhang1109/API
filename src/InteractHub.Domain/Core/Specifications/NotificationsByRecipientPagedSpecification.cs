using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class NotificationsByRecipientPagedSpecification : BaseSpecification<Notification>
    {
        public NotificationsByRecipientPagedSpecification(Guid recipientId, int skip, int take)
            : base(x => x.RecipientId == recipientId)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
            ApplyPaging(skip, take);
        }
    }
}
