using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FollowersByUserSpecification : BaseSpecification<UserFollow>
    {
        public FollowersByUserSpecification(Guid userId)
            : base(x => x.FollowingId == userId)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
