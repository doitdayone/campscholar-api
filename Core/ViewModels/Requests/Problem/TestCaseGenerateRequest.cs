namespace Core.ViewModels.Requests.Problem
{
    public class TestCaseGenerateRequest
    {
        public required string ProblemId { get; set; }

        public string? ProblemDescription { get; set; }

        public string? MainSolution { get; set; }

        public int? NumberOfTestCases { get; set; }

        public List<SampleTestCase>? ExistingTestCases { get; set; }
    }

    public class SampleTestCase
    {
        public required string Input { get; set; }
        public required string Output { get; set; }
    }
}
