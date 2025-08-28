using Core.Enums;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Submission
{
    public class ExecuteSubmissionResponse
    {
        [JsonPropertyName("submissionError")]
        public SubmissionError? Error { get; set; }

        [JsonPropertyName("executeResultList")]
        public List<ExecuteResultResponse>? ExecuteResultList { get; set; }
    }

    public class SubmissionError
    {
        [JsonPropertyName("status")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required SubmissionErrorStatus Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    public class ExecuteResultResponse
    {
        [JsonPropertyName("test_case")]
        public required string TestCaseId { get; set; }

        [JsonPropertyName("passed")]
        public bool IsPassed { get; set; }

        [JsonPropertyName("user_output")]
        public required string UserOutput { get; set; }

        [JsonPropertyName("execution_time")]
        public double ExecutionTime { get; set; }

        [JsonPropertyName("memory_usage_mb")]
        public double MemoryUsageInMB { get; set; }
    }
}
