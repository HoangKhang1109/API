namespace InteractHub.Application.Models.Requests
{
    public class ProcessPostReportReq
    {
        public bool ShouldTakeAction { get; set; }
        public string? ResolutionNote { get; set; }
    }
}
