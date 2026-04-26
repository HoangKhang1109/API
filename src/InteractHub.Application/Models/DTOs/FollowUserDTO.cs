namespace InteractHub.Application.Models.DTOs
{
    public class FollowUserDTO
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTimeOffset FollowedOn { get; set; }
    }
}
