using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using Core.ViewModels.Responses.TeamInvolvement;
using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Responses.Team
{
    public class TeamResponse : EntityResponseBase
    {
        public string? Name { get; set; }
        public Guid LeaderId { get; set; }
        public string? ContestRegistrationStatus { get; set; }
        public Guid ContestId { get; set; }
        public string ContestName { get; set; } = string.Empty;
        public string? ContestStatus { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int TeamSize { get; set; }
        public List<TeamInvolvementResponse>? Involvements { get; set; }
    }
}
