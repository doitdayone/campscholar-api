
namespace Core.ViewModels.Responses.Submission
{
    public class ScoreFeedbackResponse
    {
        public Guid SubmissionId { get; set; }
        public double Score { get; set; }
        public string Feedback { get; set; } = string.Empty;
    }
}
