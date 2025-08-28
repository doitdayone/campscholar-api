namespace Core.ViewModels.Requests.Problem
{
    public class ExcuteSQLRequest
    {
        public string ProblemId { get; set; } = default!;
        public string SqlRaw { get; set; } = default!;
    }
}
