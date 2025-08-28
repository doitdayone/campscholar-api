using Core.Enums;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Classroom
{
    public class StudentTopicListResponse
    {
        public Guid TopicId { get; set; }
        public string? TopicName { get; set; }
        public int SolvedProblems { get; set; }
        public int TotalProblems { get; set; }
        public double ProgressPercentage { get; set; }
        public string? AverageDifficulty { get; set; }
        public List<TopicProblemResponse> Problems { get; set; } = new();
    }

    public class TopicProblemResponse
    {
        public Guid ProblemId { get; set; }
        public string? ProblemName { get; set; }
        public DifficultyLevel Difficulty { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ResolvedStatus ResolvedStatus { get; set; }
    }

    public class ProblemInfo
    {
        public Guid Id { get; set; }
        public Guid? TopicId { get; set; }
        public string? Name { get; set; }
        public DifficultyLevel DifficultyLevel { get; set; }
    }
}
