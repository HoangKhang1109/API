using InteractHub.Application.Models.Responses;

namespace InteractHub.Application.Interfaces
{
    public interface IFriendService
    {
        Task<SendFriendRequestRes> SendFriendRequest(Guid currentUserId, Guid targetUserId);
        Task<bool> CancelFriendRequest(Guid currentUserId, Guid requestId);
        Task<bool> AcceptFriendRequest(Guid currentUserId, Guid requestId);
        Task<bool> RejectFriendRequest(Guid currentUserId, Guid requestId);
        Task<GetFriendRequestsRes> GetPendingReceivedRequests(Guid currentUserId);
        Task<GetFriendRequestsRes> GetPendingSentRequests(Guid currentUserId);
        Task<GetFriendsRes> GetFriends(Guid currentUserId);
        Task<bool> RemoveFriend(Guid currentUserId, Guid targetUserId);
        Task<bool> Follow(Guid currentUserId, Guid targetUserId);
        Task<bool> Unfollow(Guid currentUserId, Guid targetUserId);
        Task<GetFollowUsersRes> GetFollowers(Guid currentUserId);
        Task<GetFollowUsersRes> GetFollowing(Guid currentUserId);
        Task<GetFriendRelationshipStatusRes> GetRelationshipStatus(Guid currentUserId, Guid targetUserId);
    }
}
