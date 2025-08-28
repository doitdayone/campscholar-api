using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class SubmissionHistory : EntityNameAuditActive
    {
        public Guid UserId { get; set; }

        public Guid ProblemId { get; set; }

        public string? SubmissionCode { get; set; }

        public Language Language { get; set; }

        public int TotalPassedTestCases { get; set; }

        public int TotalTestCases { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }

        public string? Feedback { get; set; }

        public double TotalMemoryUsageInMB { get; set; }

        public string? GradingResult { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        [ForeignKey(nameof(ProblemId))]
        public virtual Problem? Problem { get; set; }
    }
}
