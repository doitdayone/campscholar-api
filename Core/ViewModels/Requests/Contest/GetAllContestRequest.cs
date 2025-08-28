using CleanBase.Core.Constants;
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;
using CleanBase.Core.ViewModels.Request;
using CleanBase.Core.ViewModels.Request.Filter;
using ContestEntity = Core.Entities.Contest;

namespace Core.ViewModels.Requests.Contest
{
    public class GetAllContestRequest : GetAllRequest
    {
        public ContestFilter ContestFilter { get; set; } = new();
    }

    public class ContestFilter : IFilterRequestBase
    {
        [FilterField(nameof(FilterType.Contains), "Name")]
        public string? Name { get; set; }

        [FilterField(nameof(FilterType.Range), "CreatedDate")]
        public DataRange<DateTime>? CreatedDateRange { get; set; }

        [FilterField(nameof(FilterType.Equals), "CreatedDate")]
        public DateTime? CreatedDateEqual { get; set; }

        [FilterField(nameof(FilterType.NotEquals), nameof(ContestEntity.Status))]
        public string? StatusNotEqual { get; set; }

        [FilterField(nameof(FilterType.Equals), nameof(ContestEntity.Status))]
        public string? StatusEqual { get; set; }

        [FilterField(nameof(FilterType.GreaterThan), "TeamSize")]
        public int? MinTeamSize { get; set; }

        [FilterField(nameof(FilterType.LessThan), "TeamSize")]
        public int? MaxTeamSize { get; set; }

        [FilterField(nameof(FilterType.StartsWith), "Name")]
        public string? NameStartsWith { get; set; }

        [FilterField(nameof(FilterType.EndsWith), "Name")]
        public string? NameEndsWith { get; set; }

        [FilterField(nameof(FilterType.NotIn), "ContestAuthorId")]
        public IEnumerable<Guid>? ExcludedAuthorIds { get; set; }

        [FilterField(nameof(FilterType.In), "Status")]
        public IEnumerable<string>? IncludedNames { get; set; }
    }
}
