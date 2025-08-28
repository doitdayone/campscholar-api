using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Team : EntityNameAuditActive
    {
        public Guid ContestId { get; set; }

        public Guid LeaderId { get; set; }

        public double TotalScore { get; set; }

        public ContestRegistrationStatus ContestRegistrationStatus { get; set; } 

        [ForeignKey(nameof(ContestId))]
        public virtual Contest? Contest { get; set; }

        [ForeignKey(nameof(LeaderId))]
        public virtual User? Leader { get; set; }

        public virtual ICollection<TeamInvolvement>? TeamInvolvements { get; set; }
    }
}