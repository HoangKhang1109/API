using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FriendshipByUsersSpecification : BaseSpecification<Friendship>
    {
        public FriendshipByUsersSpecification(Guid userId, Guid friendUserId)
            : base(x => x.UserId == userId && x.FriendUserId == friendUserId)
        {
        }
    }
}
