namespace InteractHub.Application.Models.DTOs
{
    public class FriendRelationshipStatusDTO
    {
        public Guid TargetUserId { get; set; }
        public bool IsFriend { get; set; }
        public bool HasPendingRequestFromCurrentUser { get; set; }
        public bool HasPendingRequestToCurrentUser { get; set; }
        public bool IsFollowing { get; set; }
        public bool IsFollowedByTargetUser { get; set; }
    }
}
