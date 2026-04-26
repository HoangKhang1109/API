using InteractHub.Domain.Enums;

namespace InteractHub.Application.Models.DTOs
{
    public class FriendRequestDTO
    {
        public Guid Id { get; set; }
        public Guid RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterEmail { get; set; } = string.Empty;
        public Guid AddresseeId { get; set; }
        public string AddresseeName { get; set; } = string.Empty;
        public string AddresseeEmail { get; set; } = string.Empty;
        public FriendRequestStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public DateTimeOffset CreatedOn { get; set; }
        public DateTimeOffset? RespondedOn { get; set; }
    }
}
