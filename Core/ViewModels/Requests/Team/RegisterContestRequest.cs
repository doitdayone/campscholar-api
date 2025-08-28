namespace Core.ViewModels.Requests.Team
{
    public class RegisterContestRequest
    {
        public Guid TeamId { get; set; }
        public Guid ContestId { get; set; }
        public required bool IsInvidual { get; set; }
    }
}
