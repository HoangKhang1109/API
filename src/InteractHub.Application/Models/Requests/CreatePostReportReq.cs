namespace InteractHub.Application.Models.Requests
{
    public class CreatePostReportReq
    {
        public Guid PostId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
