namespace Core.ViewModels.Responses.Leaderboard
{
    public class MemberDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool IsLeader { get; set; }
        public string? Avatar { get; set; }
    }
}
