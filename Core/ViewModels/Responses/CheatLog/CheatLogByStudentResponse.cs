namespace Core.ViewModels.Responses.CheatLog
{
    public class CheatLogByStudentResponse
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public List<CheatLogResponse> CheatLogs { get; set; } = new();
    }
}
