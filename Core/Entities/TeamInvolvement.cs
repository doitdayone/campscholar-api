using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class TeamInvolvement : EntityNameAuditActive
    {
        public Guid TeamId { get; set; }

        public Guid MemberId { get; set; }

        public bool IsLeader { get; set; }

        [ForeignKey(nameof(TeamId))]
        public virtual Team? Team { get; set; }

        [ForeignKey(nameof(MemberId))]
        public virtual User? Member { get; set; }

        public TeamInvolvementStatus Status { get; set; } = TeamInvolvementStatus.Pending;
    }
}