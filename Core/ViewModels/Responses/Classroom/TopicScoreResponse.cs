
namespace Core.ViewModels.Responses.Classroom
{
    public class TopicScoreResponse
    {
        public string TopicName { get; set; } = string.Empty;
        public List<StudentScoreResponse> StudentScores { get; set; } = new List<StudentScoreResponse>();
    }
    public class StudentScoreResponse
    {
        public Guid StudentId { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public List<ProblemScoreResponse> Scores { get; set; } = new List<ProblemScoreResponse>();
        public string TotalScore { get; set; } = "0 / 0";
        public double ScoreOutOf10 { get; set; } = 0;
        public string Progress { get; set; } = "0%";
    }
    public class ProblemScoreResponse
    {
        public string ProblemName { get; set; } = string.Empty;
        public double MaxScore { get; set; }
        public double ScoreEarned { get; set; }
        public bool IsPassed { get; set; }
    }

}
