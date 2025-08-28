namespace Core.ViewModels.Requests.Submission
{
    public class RunSQLSubmissionRequest
    {
        public Guid ProblemId { get; set; }
        public string Query { get; set; } = string.Empty;
        public string AnswerQuery { get; set; } = string.Empty;
    }
}
