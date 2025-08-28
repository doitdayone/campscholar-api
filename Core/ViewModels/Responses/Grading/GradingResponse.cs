using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;

namespace Core.ViewModels.Responses.Grading
{
    public class GradingResponse : EntityResponseBase
    {
        public Guid SubmissionId { get; set; }

        public Guid? GradedById { get; set; }

        public GradingMethod GradingMethod { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }

        public bool IsPassed { get; set; }
    }
}
