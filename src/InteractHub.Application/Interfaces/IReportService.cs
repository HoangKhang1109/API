using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;

namespace InteractHub.Application.Interfaces
{
    public interface IReportService
    {
        Task<CreatePostReportRes> CreatePostReport(Guid currentUserId, CreatePostReportReq request);
        Task<GetPostReportsRes> GetMyReports(Guid currentUserId);
        Task<GetPostReportsRes> GetPendingReports();
        Task<ProcessPostReportRes> ProcessReport(Guid currentUserId, Guid reportId, ProcessPostReportReq request);
    }
}
