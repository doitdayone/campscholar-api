using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Problem;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/problems")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class ProblemController : CRUDBaseController<Problem, ProblemRequest, ProblemResponse, GetAllProblemRequest, IProblemService>
    {
        public ProblemController(ICoreProvider coreProvider, IProblemService problemService)
            : base(coreProvider, problemService)
        {
        }

        [HttpGet("{id:guid}")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ExecuteCodeAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<ProblemResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetProblemById(Guid id)
        {
            var result = await Service.GetProblemByIdAsync(id);
            return CreateSuccessResult(result);
        }

        [HttpGet("by-category/{categoryId:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllProblemsByCategory(Guid categoryId, [FromQuery] GetAllProblemRequest request)
        {
            var result = await Service.GetAllProblemsByCategoryAsync(categoryId, request);
            return CreateSuccessResult(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllProblems([FromQuery] GetAllProblemRequest request)
        {
            var result = await Service.GetAllProblemsAsync(request);
            return CreateSuccessResult(result);
        }

        [HttpPut]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ContestOrganizerAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CreateOrUpdateProblem([FromBody] ProblemRequest request)
        {
            var result = await Service.CreateOrUpdateProblemAsync(request);
            return CreateSuccessResult(result);
        }

        [HttpPut("create-or-update")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ContestOrganizerAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CreateOrUpdateProblemInternal([FromBody] ProblemRequest request)
        {
            var result = await this.CreateOrUpdateInternal(request);
            return CreateSuccessResult(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ContestOrganizerAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeActive(Guid id)
        {
            await Service.DeActiveProblemAsync(id);
            return CreateSuccessResult("Action Success");
        }

        [HttpGet("problem-analysis")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ContestOrganizerAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<ProblemAnalysicResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetProblemsInteractionAnalysics(Guid authorId)
        {
            var result = await Service.GetProblemsInteractionAnalysicByAuthorAsync(authorId);
            return CreateSuccessResult(result);
        }

        [HttpGet("problem-difficult-analysis")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.ContestOrganizerAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<ProblemDifficultyResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetProblemDifficulty(Guid authorId)
        {
            var result = await Service.GetProblemDifficultyDistributionByAuthorAsync(authorId);
            return CreateSuccessResult(result);
        }

        [HttpGet("problem-trend-analysis")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.ContestOrganizerAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<List<InteractionTrendResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetProblemTrend(Guid authorId)
        {
            var result = await Service.GetStudentInteractionTrendByAuthorAsync(authorId);
            return CreateSuccessResult(result);
        }

        [HttpGet("assignable-for-topic/{topicId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorWriteAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAssignableProblemsForTopic(Guid topicId, [FromQuery] GetAllProblemRequest request)
        {
            var result = await Service.GetAssignableProblemsForTopicAsync(topicId, request);
            return CreateSuccessResult(result);
        }

        [HttpGet("assignable-for-contest/{contestId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.ContestOrganizerAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAssignableProblemsForContest(Guid contestId, [FromQuery] GetAllProblemRequest request)
        {
            var result = await Service.GetAssignableProblemsForContestAsync(contestId, request);
            return CreateSuccessResult(result);
        }

        [HttpPost("create-schema")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.ContestOrganizerAccess
           )]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CreateSchema([FromBody] ExcuteSQLRequest request)
        {
            await Service.CreateSchemaAsync(request);
            return Ok(new { message = "Schema created successfully." });
        }

        [HttpPost("insert-data")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.ContestOrganizerAccess
           )]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> InsertData([FromBody] ExcuteSQLRequest request)
        {
            await Service.InsertDataAsync(request);
            return Ok(new { message = "Data inserted successfully." });
        }

        [HttpGet("by-contest/{contestId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
           )]
        [ProducesResponseType(typeof(ActionResponse<List<PreviewProblemInContestResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetProblemsByContest(Guid contestId, Guid? teamId)
        {
            var result = await Service.GetPreviewProblemsByContestAsync(contestId, teamId);
            return CreateSuccessResult(result);
        }

        [HttpGet("difficulty-insights")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
        [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetDifficultyInsights([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (from > to)
                return CreateFailResult("Invalid date range.");

            from = DateTime.SpecifyKind(from, DateTimeKind.Utc);
            to = DateTime.SpecifyKind(to, DateTimeKind.Utc);

            return CreateSuccessResult(await Service.GetProblemDifficultyStatsAsync(from, to));
        }
    }
}
