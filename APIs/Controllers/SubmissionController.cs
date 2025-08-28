using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Submission;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace APis.Controllers
{
    namespace APis.Controllers
    {
        [Route("api/submissions")]
        [ApiController]
        [ApiExplorerSettings(IgnoreApi = false)]
        public class SubmissionController : CRUDBaseController<Submission, SubmissionRequest, SubmissionResponse, GetAllSubmissionRequest, ISubmissionService>
        {
            private readonly ISubmissionHistoryService _submissionHistoryService;
            private readonly IUserService _userService;
            public SubmissionController(ICoreProvider coreProvider,
                ISubmissionService service,
                ISubmissionHistoryService submissionHistoryService,
                IUserService userService) : base(coreProvider, service)
            {
                _submissionHistoryService = submissionHistoryService;
                _userService = userService;

            }

            [HttpPost("run")]
            [Authorize(
                        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
                        Policy = ApiPolicy.ExecuteCodeAccess
                        )]
            [ProducesResponseType(typeof(ActionResponse<ExecuteSubmissionResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> RunPreview([FromBody] RunSubmissionRequest request)
            {
                var response = await Service.RunPublicTestCasesSubmissionAsync(request);
                return CreateSuccessResult(response);
            }

            [HttpPost("submit")]
            [Authorize(
                        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
                        Policy = ApiPolicy.WriteAccess
                        )]
            [ProducesResponseType(typeof(ActionResponse<ExecuteSubmissionResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(ActionResponse<GradingAfterExecuteResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> Submit([FromBody] SubmissionRequest request)
            {
                var userId = IdentityProvider.Identity.UserId;
                request.UserId = userId;

                var runSubmissionRequest = new RunSubmissionRequest
                {
                    ProblemId = request.ProblemId,
                    SubmissionCode = request.SubmissionCode,
                    Language = request.Language,
                };
                var executeResult = await Service.RunAllTestCasesSubmissionAsync(runSubmissionRequest);

                if (executeResult.Error is not null)
                {
                    return CreateSuccessResult(executeResult);
                }

                var submission = await Service.CreateOrUpdateSubmissionAsync(request);

                var gradingResult = await Service.GradeSubmissionAsync(executeResult, submission.Id, submission.SubmissionCount);
                var gradingResultJson = JsonSerializer.Serialize(gradingResult);

                // create submission history
                var submissionHistory = new CreateSubmissionHistoryRequest
                {
                    UserId = submission.UserId,
                    ProblemId = submission.ProblemId,
                    SubmissionCode = submission.SubmissionCode,
                    Language = submission.Language,
                    Runtime = gradingResult.Runtime,
                    TotalPassedTestCases = gradingResult.TotalPassedTestCases,
                    TotalTestCases = gradingResult.TotalTestCases,
                    TotalMemoryUsageInMB = gradingResult.TotalMemoryUsageInMB,
                    Score = gradingResult.Score,
                    GradingResult = gradingResultJson
                };
                await _submissionHistoryService.CreateSubmissionHistoryAsync(submissionHistory);
                await _submissionHistoryService.RemoveLastIfExeedMaxHistoryNumberAsync(submissionHistory.UserId, submissionHistory.ProblemId);
                return CreateSuccessResult(gradingResult);
            }

            [HttpPost("sql-submit")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<ExecuteSubmissionResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(ActionResponse<GradingAfterExecuteResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> SubmitSQL([FromBody] SubmissionRequest request)
            {
                var runSubmissionRequest = new RunSQLSubmissionRequest
                {
                    ProblemId = request.ProblemId,
                    Query = request.SubmissionCode,
                    AnswerQuery = ""
                };

                var executeResult = await Service.RunSQLSubmissionAsync(runSubmissionRequest);

                if (executeResult.Error is not null)
                {
                    return CreateSuccessResult(executeResult);
                }

                var submission = await Service.CreateOrUpdateSubmissionAsync(request);

                var gradingResult = await Service.GradeSQLSubmissionAsync(executeResult, submission.Id, submission.SubmissionCount);
                var gradingResultJson = JsonSerializer.Serialize(gradingResult);

                var submissionHistory = new CreateSubmissionHistoryRequest
                {
                    UserId = submission.UserId,
                    ProblemId = submission.ProblemId,
                    SubmissionCode = submission.SubmissionCode,
                    Language = Core.Enums.Language.MSSQL,
                    Runtime = gradingResult.Runtime,
                    TotalPassedTestCases = gradingResult.Correct.GetValueOrDefault(false) ? 1 : 0,
                    TotalTestCases = 1,
                    TotalMemoryUsageInMB = gradingResult.TotalMemoryUsageInMB,
                    Score = gradingResult.Score,
                    GradingResult = gradingResultJson
                }; ;
                await _submissionHistoryService.CreateSubmissionHistoryAsync(submissionHistory);
                await _submissionHistoryService.RemoveLastIfExeedMaxHistoryNumberAsync(submissionHistory.UserId, submissionHistory.ProblemId);
                return CreateSuccessResult(gradingResult);
            }

            [HttpGet("current")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<SubmissionResponse?>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetCurrentSubmission(Guid userId, Guid problemId)
            {
                return CreateSuccessResult(await Service.GetCurrentSubmissionAsync(userId, problemId));
            }

            [HttpGet("histories")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<List<SubmissionHistoryResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAllHistories(Guid userId, Guid problemId)
            {
                return CreateSuccessResult(await _submissionHistoryService.GetSubmissionHistoriesAsync(userId, problemId));
            }

            [HttpGet("histories/{id}")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<SubmissionHistoryResponse?>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetHistoryById(Guid id)
            {
                return CreateSuccessResult(await _submissionHistoryService.GetSubmissionHistoryByIdAsync(id));
            }

            [HttpGet("class-manage-submission")]
            [Authorize(
                        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
                        Policy = ApiPolicy.InstructorReadAccess
                        )]
            [ProducesResponseType(typeof(ActionResponse<StudentSubmissionDetailResponse?>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetStudentSubmission(Guid userId, Guid problemId)
            {
                return CreateSuccessResult(await Service.GetStudentSubmissionAsync(userId, problemId));
            }

            [HttpGet("{submissionId}/score-feedback")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = ApiPolicy.InstructorReadAccess)]
            [ProducesResponseType(typeof(ActionResponse<ScoreFeedbackResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetScoreAndFeedback(Guid submissionId)
            {
                var result = await Service.GetScoreAndFeedbackAsync(submissionId);
                return CreateSuccessResult(result);
            }

            [HttpPost("{submissionId}/update-score")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = ApiPolicy.InstructorWriteAccess)]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> UpdateScore(Guid submissionId, [FromBody] UpdateScoreRequest request)
            {
                await Service.UpdateScoreAsync(submissionId, request.Score);
                return CreateSuccessResult(true);
            }

            [HttpPost("{submissionId}/update-feedback")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = ApiPolicy.InstructorWriteAccess)]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> UpdateFeedback(Guid submissionId, [FromBody] UpdateFeedbackRequest request)
            {
                await Service.UpdateFeedbackAsync(submissionId, request.Feedback);
                return CreateSuccessResult(true);
            }

            [HttpGet("total")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
            [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
            public async Task<IActionResult> GetTotalSubmissionHistories()
            {
                return CreateSuccessResult(await _submissionHistoryService.GetTotalSubmissionHistoryAsync());
            }

            [HttpGet("user-activity")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
            [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
            public async Task<IActionResult> GetUserActivity([FromQuery] DateTime from, [FromQuery] DateTime to)
            {
                if (from > to)
                    return CreateFailResult("Invalid date range.");

                from = DateTime.SpecifyKind(from, DateTimeKind.Utc);
                to = DateTime.SpecifyKind(to, DateTimeKind.Utc);

                from = DateTime.SpecifyKind(from, DateTimeKind.Utc);
                to = DateTime.SpecifyKind(to, DateTimeKind.Utc);

                var userActivity = await _userService.GetDailyActiveUsersAsync(from, to);
                var submissions = await _submissionHistoryService.GetDailySubmissionsAsync(from, to);

                return CreateSuccessResult(new
                {
                    dailyActiveUsers = userActivity,
                    submissions
                });
            }

            [HttpGet("language-insights")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
            [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
            public async Task<IActionResult> GetLanguageInsights([FromQuery] DateTime from, [FromQuery] DateTime to)
            {
                if (from > to)
                    return CreateFailResult("Invalid date range.");

                from = DateTime.SpecifyKind(from, DateTimeKind.Utc);
                to = DateTime.SpecifyKind(to, DateTimeKind.Utc);

                return CreateSuccessResult(await _submissionHistoryService.GetLanguageInsightsAsync(from, to));
            }

        }
    }
}