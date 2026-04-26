using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;

namespace InteractHub.Domain.Core.Specifications
{
    public class PostReportsByStatusSpecification : BaseSpecification<PostReport>
    {
        public PostReportsByStatusSpecification(ReportStatus status)
            : base(x => x.Status == status)
        {
            ApplyOrderByDescending(x => x.CreatedOn);
        }
    }
}
