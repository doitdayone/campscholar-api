using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.User
{
    public class UserResponse : EntityResponseBase
    {
        public required string UserName { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public required string Email { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public int TotalProblemScore { get; set; }
        public int TotalContestParticipated { get; set; }
        public int ProblemParticipationStreak { get; set; }
    }
}
