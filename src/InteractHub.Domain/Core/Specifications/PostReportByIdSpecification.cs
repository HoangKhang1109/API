using InteractHub.Domain.Entities;

namespace InteractHub.Domain.Core.Specifications
{
    public class PostReportByIdSpecification : BaseSpecification<PostReport>
    {
        public PostReportByIdSpecification(Guid reportId)
            : base(x => x.Id == reportId)
        {
        }
    }
}
