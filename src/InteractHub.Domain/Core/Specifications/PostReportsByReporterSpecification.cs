using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class PostReportsByReporterSpecification : BaseSpecification<PostReport>
    {
        public PostReportsByReporterSpecification(Guid reporterId)
            : base(x => x.ReporterId == reporterId)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
