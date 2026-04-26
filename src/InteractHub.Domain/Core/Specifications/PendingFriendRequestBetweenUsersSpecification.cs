using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Core.Specifications
{
    public class PendingFriendRequestBetweenUsersSpecification : BaseSpecification<FriendRequest>
    {
        public PendingFriendRequestBetweenUsersSpecification(Guid requesterId, Guid addresseeId)
            : base(x => x.RequesterId == requesterId
                && x.AddresseeId == addresseeId
                && x.Status == FriendRequestStatus.Pending)
        {
        }
    }
}
