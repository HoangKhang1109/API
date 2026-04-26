using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetFollowUsersRes
    {
        public IList<FollowUserDTO> Data { get; set; } = new List<FollowUserDTO>();
    }
}
