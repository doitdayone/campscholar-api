
namespace Core.ViewModels.Responses.Leaderboard
{
    public class TeamLeaderboardDto
    {
        public Guid Id { get; set; }
        public int Rank { get; set; }
        public int TeamSize { get; set; }
        public string? Name { get; set; }
        public double Score { get; set; }
        public int ProblemsSolved { get; set; }
        public int TotalProblems { get; set; }
        public string? TotalTime { get; set; }
        public int Submissions { get; set; }
        public List<MemberDto> Members { get; set; } = new List<MemberDto>();
        public List<ProblemStatusDto> ProblemStatuses { get; set; } = new List<ProblemStatusDto>();
    }
}
