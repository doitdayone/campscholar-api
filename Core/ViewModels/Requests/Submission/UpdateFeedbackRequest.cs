
namespace Core.ViewModels.Requests.Submission
{
    public class UpdateScoreRequest
    {
        public double Score { get; set; }
    }

    public class UpdateFeedbackRequest
    {
        public string Feedback { get; set; } = string.Empty;
    }
}
