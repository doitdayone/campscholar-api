
namespace Core.ViewModels.Responses.Leaderboard
{
    public class ContestAnalysisResult
    {
        public ContestSummary Contest { get; set; } = new ContestSummary();
        public List<ProblemSummary> Problems { get; set; } = new List<ProblemSummary>();
        public List<SubmissionResult> Submissions { get; set; } = new List<SubmissionResult>();
        public List<TeamResult> Teams { get; set; } = new List<TeamResult>();
        public ContestStatistics Statistics { get; set; } = new ContestStatistics();
    }

    public class ContestSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? StartTime { get; set; } 
        public string? EndTime { get; set; } 
        public string? Status { get; set; }
        public int TotalTeams { get; set; }
        public int TotalParticipants { get; set; }
        public int TotalSubmissions { get; set; }
        public int TeamSize { get; set; }
        public UserSummary CreatedBy { get; set; } = new UserSummary();
    }

    public class ProblemSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int Difficulty { get; set; } // 1-5
        public string? FileName { get; set; }
        public double MaxScore { get; set; }
        public bool IsPublic { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? LastUpdated { get; set; } // ISO format
        public string? Type { get; set; }
    }

    public class SubmissionResult
    {
        public Guid Id { get; set; }
        public Guid ProblemId { get; set; }
        public UserSummary SubmittedBy { get; set; } = new UserSummary();
        public string? SubmittedAt { get; set; }
        public string? Status { get; set; }
        public int PassedTestCases { get; set; }
        public int TotalTestCases { get; set; }
        public double Score { get; set; }
        public string? Language { get; set; }
    }

    public class TeamResult
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int Rank { get; set; }
        public double Score { get; set; }
        public int ProblemsSolved { get; set; }
        public int SubmissionsCount { get; set; }
        public List<TeamMember> Members { get; set; } = new List<TeamMember>();
    }

    public class TeamMember
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool IsLeader { get; set; }
        public string? Avatar { get; set; }
    }

    public class UserSummary
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Avatar { get; set; }
    }

    public class ContestStatistics
    {
        public int TotalProblems { get; set; }
        public int SolvedProblems { get; set; }
        public double AverageScore { get; set; }
        public double HighestScore { get; set; }
        public int TotalSubmissions { get; set; }
        public Dictionary<string, int> LanguagesUsed { get; set; } = new Dictionary<string, int>();
    }
}
