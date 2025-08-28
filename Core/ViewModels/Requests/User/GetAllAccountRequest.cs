using CleanBase.Core.Constants;
using CleanBase.Core.CustomAttribute;
using CleanBase.Core.Entities.Base;
using CleanBase.Core.ViewModels.Request;
using CleanBase.Core.ViewModels.Request.Filter;

namespace Core.ViewModels.Requests.User
{
    public class GetAllAccountRequest : GetAllRequest
    {
        public AccountFilter AccountFilter { get; set; } = new();
    }

    public class AccountFilter : IFilterRequestBase
    {
        [FilterField(nameof(FilterType.Contains), "Name")]
        public string? Name { get; set; }

        [FilterField(nameof(FilterType.Contains), "Code")]
        public string? Code { get; set; }

        [FilterField(nameof(FilterType.Contains), "Email")]
        public string? Email { get; set; }

        [FilterField(nameof(FilterType.Equals), "Id")]
        public Guid? IdEqual { get; set; }

        [FilterField(nameof(FilterType.Equals), "IsDeleted")]
        public bool? IsDeleted { get; set; }
    }
}
