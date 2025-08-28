using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.TestCase
{
    public class TestCaseResponse : EntityResponseBase
    {
        public Guid ProblemId { get; set; }

        public string? InputData { get; set; }

        public string? ExpectedOutput { get; set; }

        public bool IsPublic { get; set; }
    }
}
