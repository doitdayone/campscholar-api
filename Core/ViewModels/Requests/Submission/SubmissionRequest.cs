using CleanBase.Core.ViewModels.Request.Base;
using Core.Enums;

namespace Core.ViewModels.Requests.Submission
{
    public class SubmissionRequest : EntityRequestBase
    {
        public Guid? UserId { get; set; }

        public Guid ProblemId { get; set; }

        public required string SubmissionCode { get; set; }

        public required Language Language { get; set; }
    }
}
