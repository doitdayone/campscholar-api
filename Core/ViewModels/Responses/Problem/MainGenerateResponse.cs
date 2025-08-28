using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Problem
{
    public class MainGenerateResponse
    {
        [JsonPropertyName("response")]
        public MainGenerateResult Response { get; set; } = new MainGenerateResult();
    }

    public class MainGenerateResult
    {
        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("problemId")]
        public string? ProblemId { get; set; }

        [JsonPropertyName("problemContent")]
        public string? ProblemContent { get; set; }
    }
}
