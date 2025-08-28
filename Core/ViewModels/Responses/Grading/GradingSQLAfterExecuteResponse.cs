using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;

namespace Core.ViewModels.Responses.Grading
{
    public class GradingSQLAfterExecuteResponse : EntityResponseBase
    {
        public Guid SubmissionId { get; set; }
        public int TotalPassedTestCases { get; set; }

        public int TotalTestCases { get; set; }

        public Guid? GradedById { get; set; }

        public GradingMethod GradingMethod { get; set; }
    

        public double Runtime { get; set; }

        public double Score { get; set; }

        public string? Feedback { get; set; }
        public string? Error { get; set; }
        public bool? Correct { get; set; }
        public int SubmissionCount { get; set; }
        public double TotalMemoryUsageInMB { get; set; }
        public string? Reason { get; set; }
        public string TableName { get; set; } = string.Empty;
        public List<string> Headers { get; set; } = new();
        public List<string> ExpectedHeaders { get; set; } = new();
        public List<List<object>> Result { get; set; } = new();
        public List<List<object>> ExpectedResult { get; set; } = new();
    }

}
