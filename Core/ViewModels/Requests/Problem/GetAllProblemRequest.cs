using CleanBase.Core.Constants;
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;
using CleanBase.Core.ViewModels.Request;
using ProblemEntity = Core.Entities.Problem;
namespace Core.ViewModels.Requests.Problem
{
    public class GetAllProblemRequest : GetAllRequest
    {
        public new ProblemFilter Filter { get; set; } = new();
    }

    public class ProblemFilter : IFilterRequestBase
    {
        [FilterField(nameof(FilterType.In), "Status")]
        public IEnumerable<string>? Status { get; set; }

        [FilterField(nameof(FilterType.Contains), nameof(ProblemEntity.Name))]
        public string? Name { get; set; }

        [FilterField(nameof(FilterType.In), nameof(ProblemEntity.DifficultyLevel))]
        public IEnumerable<string>? DifficultyLevel { get; set; }

        [FilterField(nameof(FilterType.In), nameof(ProblemEntity.CodeTemplate))]
        public IEnumerable<string>? CodeTemplate { get; set; }

        [FilterField(nameof(FilterType.In), "Categories")]
        public IEnumerable<string>? Categories { get; set; }
    }
}
