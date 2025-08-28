using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.ViewModels.Responses.Grading
{
    public class GradingAfterExecuteResponse : EntityResponseBase
    {
        public Guid SubmissionId { get; set; }

        public Guid? GradedById { get; set; }

        public GradingMethod GradingMethod { get; set; }

        public double Runtime { get; set; }

        public double Score { get; set; }

        public string? Feedback { get; set; }

        public int TotalPassedTestCases { get; set; }

        public int TotalTestCases { get; set; }

        public int SubmissionCount { get; set; }

        [NotMapped]
        public List<GradingResultPerTestCase> GradingResultList { get; set; } = [];

        [NotMapped]
        public double TotalMemoryUsageInMB { get; set; }
    }

    public class GradingResultPerTestCase
    {
        public required string TestCaseId { get; set; }

        public bool IsPassed { get; set; }

        public required string UserOutput { get; set; }
    }
}
