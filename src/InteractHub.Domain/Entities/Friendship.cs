using InteractHub.Domain.Core.Models;

namespace InteractHub.Domain.Entities
{
    public class Friendship : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid FriendUserId { get; set; }
        public DateTimeOffset CreatedOn { get; set; }

        public ApplicationUser User { get; set; } = null!;
        public ApplicationUser FriendUser { get; set; } = null!;
    }
}
