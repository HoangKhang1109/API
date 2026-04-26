using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class UserFollowByUsersSpecification : BaseSpecification<UserFollow>
    {
        public UserFollowByUsersSpecification(Guid followerId, Guid followingId)
            : base(x => x.FollowerId == followerId && x.FollowingId == followingId)
        {
        }
    }
}
