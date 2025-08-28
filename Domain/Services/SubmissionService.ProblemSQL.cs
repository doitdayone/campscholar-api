using CleanBase.Core.Domain.Exceptions;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.ViewModels.Requests.Grading;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Problem;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Domain.Services
{
    public sealed partial class SubmissionService
    {
        public async Task<ExecuteSQLSubmissionResponse> RunSQLSubmissionAsync(RunSQLSubmissionRequest request)
        {
            try
            {
                var actualProblemId = await _problemRepository
                    .Where(p => p.Id == request.ProblemId)
                    .Select(p => p.ParentId != null ? p.ParentId : p.Id)
                    .FirstOrDefaultAsync();

                if (!actualProblemId.HasValue)
                    throw new DomainException("Problem not found", ErrorCode.NotFound);

                request.ProblemId = actualProblemId.Value;
                request.AnswerQuery = await _problemRepository
                    .Where(p => p.Id == actualProblemId)
                    .AsNoTracking()
                    .Select(p => p.SQLSolution)
                    .FirstOrDefaultAsync() ?? string.Empty;

                var requestJson = JsonSerializer.Serialize(request);
                var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

                var response = await _gradeSQLClient.PostAsync("/api/grade/submit", content);

                var responseString = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ExecuteSQLSubmissionResponse>(responseString)!;

                if (!result.Success)
                {
                    string rawError = result.Error ?? "";
                    string cleanedError = Regex.Replace(rawError, @"\b[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\.", "");

                    return new ExecuteSQLSubmissionResponse
                    {
                        Success = false,
                        Error = result.Message + (string.IsNullOrWhiteSpace(cleanedError) ? "" : "\n" + cleanedError)
                    };
                }

                return result;
            }
            catch (Exception ex)
            {
                this.Logger.Error(ex, "Error while executing SQL submission");
                return new ExecuteSQLSubmissionResponse { Success = false, Error = ex.Message };
            }
        }
        public async Task<GradingSQLAfterExecuteResponse> GradeSQLSubmissionAsync(ExecuteSQLSubmissionResponse executeResponse, Guid submissionId, int submissionCount)
        {
            double maxScore = 0;

            var problem = (await (await Repository.GetAllAsync())
                .Include(s => s.Problem)
                .FirstAsync(s => s.Id == submissionId)).Problem!;

            if (problem is ProblemInClassroom problemInClassroom) maxScore = problemInClassroom.Point!.Value;
            else if (problem is ProblemInContest problemInContest) maxScore = problemInContest.Point!.Value;

            var addGradingRequest = new GradingRequest
            {
                SubmissionId = submissionId,
                GradingMethod = GradingMethod.Automatically,
                IsPassed = executeResponse.Correct ?? false,
                Runtime = executeResponse.ExecutionTime,
                Score = executeResponse.Correct == true ? maxScore : 0
            };

            var gradingResponse = await _gradingService.CreateOrUpdateGradingAsync(addGradingRequest);

            var finalResponse = new GradingSQLAfterExecuteResponse
            {
                Correct = executeResponse.Correct,
                TotalPassedTestCases = executeResponse.Success ? 1 : 0,
                TotalTestCases = 1,
                SubmissionCount = submissionCount,
                Reason = executeResponse.Reason,
                TableName = executeResponse.TableName,
                Headers = executeResponse.Headers,
                ExpectedHeaders = executeResponse.ExpectedHeaders,
                Result = executeResponse.Result,
                ExpectedResult = executeResponse.ExpectedResult,
                TotalMemoryUsageInMB = executeResponse.MemoryUsage,
            };

            Mapper.Map(gradingResponse, finalResponse);

            if (problem is ProblemInContest contestProblem)
            {
                var contestId = contestProblem.ContestId;
                await _hubContext.Clients.Group(contestId.ToString()).SendAsync("OnUpdateLeaderboard");
            }

            return finalResponse;
        }
    }
}
