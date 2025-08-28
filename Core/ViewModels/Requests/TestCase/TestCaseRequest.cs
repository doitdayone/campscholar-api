using CleanBase.Core.ViewModels.Request.Base;

namespace Core.ViewModels.Requests.TestCase
{
    public class TestCaseRequest : EntityRequestBase
    {
        public Guid ProblemId { get; set; }

        public string? InputData { get; set; }

        public string? ExpectedOutput { get; set; }

        public bool IsPublic { get; set; }
    }
}
