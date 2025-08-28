namespace Core.ViewModels.Responses.CheatLog
{
    public class CheatLogsByContestResponse
    {
        public Guid ContestId { get; set; }
        public List<CheatLogByStudentResponse> Students { get; set; } = new();
    }
}
