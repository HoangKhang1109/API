using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetFriendsRes
    {
        public IList<FriendUserDTO> Data { get; set; } = new List<FriendUserDTO>();
    }
}
