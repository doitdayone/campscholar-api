using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Submission : EntityNameAuditActive
    {
        public Guid UserId { get; set; }

        public Guid ProblemId { get; set; }

        public string? SubmissionCode { get; set; }

        public int SubmissionCount { get; set; }

        public Language Language { get; set; }

        public string? Feedback { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        [ForeignKey(nameof(ProblemId))]
        public virtual Problem? Problem { get; set; }

        public virtual Grading? Grading { get; set; }
    }
}
