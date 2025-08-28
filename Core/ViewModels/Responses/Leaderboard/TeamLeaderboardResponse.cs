namespace Core.ViewModels.Responses.Leaderboard
{
    public class TeamLeaderboardResponse
    {
        public Guid ContestId { get; set; }
        public List<TeamLeaderboardDto> Teams { get; set; } = new List<TeamLeaderboardDto>();
    }
}
