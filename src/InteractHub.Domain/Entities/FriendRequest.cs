using InteractHub.Domain.Core.Models;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Entities
{
    public class FriendRequest : BaseEntity, IAuditableEntity
    {
        public Guid RequesterId { get; set; }
        public Guid AddresseeId { get; set; }
        public FriendRequestStatus Status { get; set; }
        public DateTimeOffset? RespondedOn { get; set; }
        public Guid? RespondedBy { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public Guid? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedOn { get; set; }

        public ApplicationUser Requester { get; set; } = null!;
        public ApplicationUser Addressee { get; set; } = null!;
    }
}
