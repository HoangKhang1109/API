using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FriendRequestByIdSpecification : BaseSpecification<FriendRequest>
    {
        public FriendRequestByIdSpecification(Guid requestId)
            : base(x => x.Id == requestId)
        {
        }
    }
}
