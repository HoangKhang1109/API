using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class FriendshipsCountByUserSpecification : BaseSpecification<Friendship>
    {
        public FriendshipsCountByUserSpecification(Guid userId)
            : base(x => x.UserId == userId)
        {
        }
    }
}
