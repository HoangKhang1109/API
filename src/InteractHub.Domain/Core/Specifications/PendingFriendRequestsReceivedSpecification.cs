using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Core.Specifications
{
    public class PendingFriendRequestsReceivedSpecification : BaseSpecification<FriendRequest>
    {
        public PendingFriendRequestsReceivedSpecification(Guid currentUserId)
            : base(x => x.AddresseeId == currentUserId && x.Status == FriendRequestStatus.Pending)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
