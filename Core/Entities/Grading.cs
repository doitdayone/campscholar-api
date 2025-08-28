using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Grading : EntityNameAuditActive
    {
        public Guid SubmissionId { get; set; }

        public Guid? GradedById { get; set; }

        public GradingMethod GradingMethod { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }

        public bool IsPassed { get; set; }

        [ForeignKey(nameof(SubmissionId))]
        public virtual Submission? Submission { get; set; }

        [ForeignKey(nameof(GradedById))]
        public virtual User? GradedBy { get; set; }
    }
}
