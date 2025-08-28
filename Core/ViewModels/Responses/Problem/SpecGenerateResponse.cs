using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Problem
{
    public class SpecGenerateResponse
    {
        [JsonPropertyName("response")]
        public SpecGenerateResult Response { get; set; }
    }

    public class SpecGenerateResult
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("problemId")]
        public string ProblemId { get; set; }

        [JsonPropertyName("problemContent")]
        public List<TestCaseSpec> ProblemContent { get; set; }
    }

    public class TestCaseSpec
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("input")]
        public string? Input { get; set; }

        [JsonPropertyName("output")]
        public string? Output { get; set; }
    }
}
