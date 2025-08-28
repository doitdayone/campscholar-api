using Core.Enums;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Submission
{
    public class StudentSubmissionDetailResponse
    {
        [JsonPropertyName("studentId")]
        public Guid StudentId { get; set; }

        [JsonPropertyName("studentCode")]
        public string StudentCode { get; set; } = string.Empty;

        [JsonPropertyName("studentName")]
        public string StudentName { get; set; } = string.Empty;

        [JsonPropertyName("problemName")]
        public required string ProblemName { get; set; }

        [JsonPropertyName("problemScore")]
        public double ProblemScore { get; set; }

        [JsonPropertyName("submissionId")]
        public Guid SubmissionId { get; set; }

        [JsonPropertyName("submissionCode")]
        public string SubmissionCode { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public Language Language { get; set; }

        [JsonPropertyName("submissionCount")]
        public int SubmissionCount { get; set; }

        [JsonPropertyName("totalExecutionTime")]
        public double TotalExecutionTime { get; set; }

        [JsonPropertyName("totalMemoryUsageInMb")]
        public double TotalMemoryUsageInMB { get; set; }

        [JsonPropertyName("testCaseResults")]
        public List<TestCaseResultResponse> TestCaseResults { get; set; } = new();

        [JsonPropertyName("isPassed")]
        public bool IsPassed { get; set; }
    }

    public class TestCaseResultResponse
    {
        [JsonPropertyName("testCaseId")]
        public string TestCaseId { get; set; } = string.Empty;

        [JsonPropertyName("input")]
        public string Input { get; set; } = string.Empty;

        [JsonPropertyName("expectedOutput")]
        public string ExpectedOutput { get; set; } = string.Empty;

        [JsonPropertyName("userOutput")]
        public string UserOutput { get; set; } = string.Empty;

        [JsonPropertyName("isPassed")]
        public bool IsPassed { get; set; }
    }
}
