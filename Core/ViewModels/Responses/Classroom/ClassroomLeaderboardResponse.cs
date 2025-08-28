namespace Core.ViewModels.Responses.Classroom
{
    public class ClassroomLeaderboardResponse
    {
        public int Rank { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentCode { get; set; }
        public string? ProblemsSolved { get; set; }  // Format "A/B"
        public double Score { get; set; }
    }
}
