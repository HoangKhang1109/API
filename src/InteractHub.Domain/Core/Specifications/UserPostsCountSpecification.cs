using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class UserPostsCountSpecification : BaseSpecification<Post>
    {
        public UserPostsCountSpecification(Guid userId) : base(x => x.UserId == userId)
        {
        }
    }
}
