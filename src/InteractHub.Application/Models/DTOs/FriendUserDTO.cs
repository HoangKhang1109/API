namespace InteractHub.Application.Models.DTOs
{
    public class FriendUserDTO
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTimeOffset Since { get; set; }
    }
}
