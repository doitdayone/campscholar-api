using Core.Enums;

namespace Core.ViewModels.Requests.Submission
{
    public class CreateSubmissionHistoryRequest
    {
        public Guid UserId { get; set; }

        public Guid ProblemId { get; set; }

        public required string SubmissionCode { get; set; }

        public required Language Language { get; set; }

        public int TotalPassedTestCases { get; set; }

        public int TotalTestCases { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }

        public string? Feedback { get; set; }

        public double TotalMemoryUsageInMB { get; set; }

        public string? GradingResult { get; set; }
    }
}
