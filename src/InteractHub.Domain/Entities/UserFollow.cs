using InteractHub.Domain.Core.Models;

namespace InteractHub.Domain.Entities
{
    public class UserFollow : BaseEntity
    {
        public Guid FollowerId { get; set; }
        public Guid FollowingId { get; set; }
        public DateTimeOffset CreatedOn { get; set; }

        public ApplicationUser Follower { get; set; } = null!;
        public ApplicationUser Following { get; set; } = null!;
    }
}
