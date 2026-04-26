using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Core.Specifications
{
    public class PendingFriendRequestsSentSpecification : BaseSpecification<FriendRequest>
    {
        public PendingFriendRequestsSentSpecification(Guid currentUserId)
            : base(x => x.RequesterId == currentUserId && x.Status == FriendRequestStatus.Pending)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
