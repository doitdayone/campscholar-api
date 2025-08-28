using Core.Enums;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Problem
{
    public class PreviewProblemInContestResponse
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public Guid CreatedBy { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DifficultyLevel Difficulty { get; set; }

        public double Point { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ResolvedStatus ResolvedStatus { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ProblemType Type { get; set; }

        public PreviewSubmissionInContestResponse? Submission { get; set; }
    }

    public class PreviewSubmissionInContestResponse
    {
        public Guid Id { get; set; }
        public string SubmittedBy { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public int TestCasesPassed { get; set; }
        public int TotalTestCases { get; set; }
        public double Score { get; set; }
    }
}
