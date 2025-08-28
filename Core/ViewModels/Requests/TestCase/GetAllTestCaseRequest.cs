using CleanBase.Core.ViewModels.Request;
using CleanBase.Core.Constants;
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;

namespace Core.ViewModels.Requests.TestCase
{
    public class GetAllTestCaseRequest : GetAllRequest
    {
        public TestCaseFilter TestCaseFilter { get; set; } = new();
    }

    public class TestCaseFilter : IFilterRequestBase
    {
        [FilterField(nameof(FilterType.Equals), "IsPrivate")]
        public bool? IsPrivate { get; set; }

        [FilterField(nameof(FilterType.Equals), "ProblemId")]
        public Guid? ProblemId { get; set; }
    }
}
