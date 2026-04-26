using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class CreatePostReportRes
    {
        public string Message { get; set; } = string.Empty;
        public PostReportDTO Data { get; set; } = new();
    }
}
