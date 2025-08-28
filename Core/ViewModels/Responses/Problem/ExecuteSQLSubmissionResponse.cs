using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Problem
{
    public class ExecuteSQLSubmissionResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("correct")]
        public bool? Correct { get; set; }

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }

        [JsonPropertyName("table_name")]
        public string TableName { get; set; } = string.Empty;

        [JsonPropertyName("headers")]
        public List<string> Headers { get; set; } = new();

        [JsonPropertyName("expectedHeaders")]
        public List<string> ExpectedHeaders { get; set; } = new();

        [JsonPropertyName("result")]
        public List<List<object>> Result { get; set; } = new();

        [JsonPropertyName("expectedResult")]
        public List<List<object>> ExpectedResult { get; set; } = new();

        [JsonPropertyName("execution_time")]
        public double ExecutionTime { get; set; } = 0.0;

        [JsonPropertyName("memory_usage")]
        public double MemoryUsage { get; set; } = 0.0;

        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; } = String.Empty;
    }
}
