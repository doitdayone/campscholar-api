namespace Core.ViewModels.Responses.Leaderboard
{
    public class ProblemStatusDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; } 
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public int PassedTestCases { get; set; }
        public int TotalTestCases { get; set; }
        public MemberDto? LastSubmittedBy { get; set; }
    }
}
