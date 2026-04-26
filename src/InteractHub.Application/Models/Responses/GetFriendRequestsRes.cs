using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetFriendRequestsRes
    {
        public IList<FriendRequestDTO> Data { get; set; } = new List<FriendRequestDTO>();
    }
}
