using CleanBase.Core.ViewModels.Request.Base;
using Core.Enums;

namespace Core.ViewModels.Requests.Grading
{
    public class GradingRequest : EntityRequestBase
    {
        public Guid SubmissionId { get; set; }

        public Guid? GradedById { get; set; }

        public bool IsPassed { get; set; }

        public GradingMethod GradingMethod { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }
    }
}
