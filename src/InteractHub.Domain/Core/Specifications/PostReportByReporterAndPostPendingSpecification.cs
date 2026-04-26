using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Core.Specifications
{
    public class PostReportByReporterAndPostPendingSpecification : BaseSpecification<PostReport>
    {
        public PostReportByReporterAndPostPendingSpecification(Guid reporterId, Guid postId)
            : base(x => x.ReporterId == reporterId
                && x.PostId == postId
                && x.Status == ReportStatus.Pending)
        {
        }
    }
}
