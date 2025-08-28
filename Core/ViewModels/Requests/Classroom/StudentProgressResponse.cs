namespace Core.ViewModels.Responses.Classroom
{
    public class StudentProgressResponse
    {
        public Guid StudentId { get; set; }
        public required string StudentCode { get; set; }
        public required string StudentName { get; set; }
        public double TotalScore { get; set; }
        public int ProblemSolved { get; set; }
        public int TotalProblem { get; set; }
        public double Progress { get; set; } // problemSolved / totalProblem
    }

    public class TopicProgressResponse
    {
        public Guid TopicId { get; set; }
        public required string TopicName { get; set; }
        public List<StudentProgressResponse> StudentProgresses { get; set; } = new();
    }
}
