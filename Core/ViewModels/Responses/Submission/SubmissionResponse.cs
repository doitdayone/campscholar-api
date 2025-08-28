using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using Core.ViewModels.Responses.Grading;

namespace Core.ViewModels.Responses.Submission
{
    public class SubmissionResponse : EntityResponseBase
    {
        public Guid UserId { get; set; }

        public Guid ProblemId { get; set; }

        public required string SubmissionCode { get; set; }

        public int SubmissionCount { get; set; }

        public required Language Language { get; set; }

        public DateTime UpdatedDate { get; set; }

        public GradingResponse? Grading { get; set; }
    }
}
