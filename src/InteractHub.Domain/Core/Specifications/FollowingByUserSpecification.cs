using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FollowingByUserSpecification : BaseSpecification<UserFollow>
    {
        public FollowingByUserSpecification(Guid userId)
            : base(x => x.FollowerId == userId)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
