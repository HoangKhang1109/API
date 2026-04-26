using InteractHub.Domain.Enums;

namespace InteractHub.Application.Models.DTOs
{
    public class PostReportDTO
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public Guid ReporterId { get; set; }
        public string ReporterName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ReportStatus Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public string? ResolutionNote { get; set; }
        public Guid? ProcessedBy { get; set; }
        public string? ProcessedByName { get; set; }
        public DateTimeOffset? ProcessedOn { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
    }
}
