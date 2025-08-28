namespace Core.ViewModels.Responses.Classroom
{
    public class StudentTopicProgressResponse
    {
        public Guid StudentId { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public double OverallProgress { get; set; }
        public List<TopicProgressTrackingResponse> Topics { get; set; } = new();
    }

    public class TopicProgressTrackingResponse
    {
        public Guid TopicId { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public bool IsExamMode { get; set; }
        public List<ProblemProgressResponse> Problems { get; set; } = new();
    }

    public class ProblemProgressResponse
    {
        public Guid ProblemId { get; set; }
        public string ProblemName { get; set; } = string.Empty;
        public double MaxScore { get; set; }
        public double ScoreEarned { get; set; }
        public string Status { get; set; } = "Not Attempted";
        public int Submissions { get; set; }
        public DateTime? LastSubmitted { get; set; }
    }

}
