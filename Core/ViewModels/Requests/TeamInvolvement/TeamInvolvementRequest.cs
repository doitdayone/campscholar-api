using CleanBase.Core.ViewModels.Request.Base;

namespace Core.ViewModels.Requests.TeamInvolvement
{
    public class TeamInvolvementRequest : EntityRequestBase
    {
        public Guid TeamId { get; set; }
        public Guid MemberId { get; set; }
        public string? MemberCode { get; set; }
    }
}
