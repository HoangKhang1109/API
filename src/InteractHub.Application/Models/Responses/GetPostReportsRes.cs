using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetPostReportsRes
    {
        public List<PostReportDTO> Data { get; set; } = new();
    }
}
