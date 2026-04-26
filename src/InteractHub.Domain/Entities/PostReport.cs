using InteractHub.Domain.Core.Models;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Entities
{
    public class PostReport : BaseEntity, IAuditableEntity
    {
        public Guid ReporterId { get; set; }
        public Guid PostId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ReportStatus Status { get; set; }
        public string? ResolutionNote { get; set; }
        public Guid? ProcessedBy { get; set; }
        public DateTimeOffset? ProcessedOn { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public Guid? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedOn { get; set; }

        public ApplicationUser Reporter { get; set; } = null!;
        public ApplicationUser? Processor { get; set; }
        public Post Post { get; set; } = null!;
    }
}
