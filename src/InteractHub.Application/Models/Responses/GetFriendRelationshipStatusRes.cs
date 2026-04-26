using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetFriendRelationshipStatusRes
    {
        public FriendRelationshipStatusDTO Data { get; set; } = new();
    }
}
