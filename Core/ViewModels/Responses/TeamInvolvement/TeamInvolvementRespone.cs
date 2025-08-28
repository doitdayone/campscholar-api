
using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;

namespace Core.ViewModels.Responses.TeamInvolvement
{
    public class TeamInvolvementResponse : EntityAuditResponseBase
    {
        public Guid TeamId { get; set; }
        public Guid MemberId { get; set; }
        public string? MemberCode { get; set; }
        public string? MemberName { get; set; }
        public bool IsLeader { get; set; }
        public string? Status { get; set; }
    }
}
