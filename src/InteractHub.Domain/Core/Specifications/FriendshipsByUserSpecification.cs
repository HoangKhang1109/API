using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FriendshipsByUserSpecification : BaseSpecification<Friendship>
    {
        public FriendshipsByUserSpecification(Guid userId)
            : base(x => x.UserId == userId)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
