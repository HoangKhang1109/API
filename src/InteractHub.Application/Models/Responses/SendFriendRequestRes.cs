using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class SendFriendRequestRes
    {
        public string Message { get; set; } = string.Empty;
        public FriendRequestDTO Data { get; set; } = new();
    }
}
