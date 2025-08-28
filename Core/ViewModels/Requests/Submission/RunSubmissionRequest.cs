using Core.Enums;

namespace Core.ViewModels.Requests.Submission
{
    public class RunSubmissionRequest
    {
        public required Guid ProblemId { get; set; }

        public required string SubmissionCode { get; set; }

        public required Language Language { get; set; }
    }
}
