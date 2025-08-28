using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Submission;

namespace Core.Services
{
    public interface ISubmissionService : IServiceBase<Submission, SubmissionRequest, SubmissionResponse, GetAllSubmissionRequest>
    {
        public Task<SubmissionResponse> CreateOrUpdateSubmissionAsync(SubmissionRequest request);

        public Task<SubmissionResponse?> GetCurrentSubmissionAsync(Guid userId, Guid problemId);

        public Task<ExecuteSubmissionResponse> RunPublicTestCasesSubmissionAsync(RunSubmissionRequest request);

        public Task<ExecuteSubmissionResponse> RunAllTestCasesSubmissionAsync(RunSubmissionRequest request);

        public Task<GradingAfterExecuteResponse> GradeSubmissionAsync(ExecuteSubmissionResponse executeResponse, Guid submissionId, int submissionCount);

        public Task<StudentSubmissionDetailResponse?> GetStudentSubmissionAsync(Guid userId, Guid problemId);

        public Task<ScoreFeedbackResponse> GetScoreAndFeedbackAsync(Guid submissionId);

        public Task UpdateScoreAsync(Guid submissionId, double newScore);

        public Task UpdateFeedbackAsync(Guid submissionId, string feedback);
        public Task<ExecuteSQLSubmissionResponse> RunSQLSubmissionAsync(RunSQLSubmissionRequest request);
        Task<GradingSQLAfterExecuteResponse> GradeSQLSubmissionAsync(ExecuteSQLSubmissionResponse executeResponse, Guid submissionId, int submissionCount);
    }
}

