using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Contest;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Contest;
using Core.ViewModels.Responses.Notification;
using Core.ViewModels.Responses.Problem;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APis.Controllers
{
    namespace APis.Controllers
    {
        [Route("api/contests")]
        [ApiController]
        [ApiExplorerSettings(IgnoreApi = false)]
        public class ContestController : CRUDBaseController<Contest, ContestRequest, ContestRespone, GetAllContestRequest, IContestService>
        {
            private readonly IProblemService _problemService;

            public ContestController(ICoreProvider coreProvider, IContestService service, IProblemService problemService) : base(coreProvider, service)
            {
                _problemService = problemService;
            }

            [HttpGet("{id}")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ContestRespone>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetById(Guid id)
            {
                return CreateSuccessResult(await Service.GetContestByIdAsync(id));
            }

            [HttpGet]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ListResult<ContestRespone>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetAll([FromQuery] GetAllContestRequest request)
            {
                return CreateSuccessResult(await Service.GetAllContestsAsync(request));
            }

            [HttpPut]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.ContestOrganizerAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<Guid>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> CreateOrUpdate([FromBody] ContestRequest entity)
            {
                return CreateSuccessResult(await Service.CreateOrUpdateAsync(entity));
            }

            [HttpDelete("{id}")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.InstructorDeleteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> DeActive(Guid id)
            {
                var isDeleted = await Service.DeActiveContestAsync(id);
                if (isDeleted)
                {
                    return CreateSuccessResult("Action Success");
                }
                return CreateFailResult("Action Failed");
            }

            [HttpPost("{contestId}/import-problems")]
            [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.ContestOrganizerAccess
               )]
            [ProducesResponseType(typeof(ActionResponse<List<ProblemResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> ImportProblemsToContest(Guid contestId, [FromBody] ImportProblemsRequest request)
            {
                var result = await _problemService.ImportProblemsToContestAsync(contestId, request);
                return CreateSuccessResult(result);
            }

            [HttpDelete("{contestId}/remove-problem")]
            [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.ContestOrganizerAccess
               )]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> RemoveProblemFromContest(Guid contestId, Guid problemId)
            {
                var result = await _problemService.RemoveProblemFromContestAsync(contestId, problemId);

                if (result)
                {
                    return CreateSuccessResult(result);
                }

                throw new DomainException($"Fail to delete problem id {problemId}", ErrorCode.BadRequest);
            }

            [HttpGet("{id}/leaderboard")]
            [AllowAnonymous]
            public async Task<IActionResult> GetTeamLeaderboard(Guid id)
            {
                var result = await Service.GetTeamLeaderboardAsync(id);
                return Ok(result);
            }

            [AllowAnonymous]
            [HttpGet("{contestId}/analysis")]
            public async Task<IActionResult> GetContestAnalysis(Guid contestId)
            {
                var result = await Service.GetContestAnalysisAsync(contestId);
                return Ok(result);
            }

            [AllowAnonymous]
            [HttpGet("{contestId}/role")]
            public async Task<ActionResult<ContestRoleResponse>> GetUserContestRole(Guid contestId)
            {
                var result = await Service.GetUserContestRoleAsync(contestId);
                return Ok(result);
            }

            [HttpPost("{contestId}/send-notification")]
            [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.ContestOrganizerAccess
               )]
            [ProducesResponseType(typeof(ActionResponse<string>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> SendNotification(Guid contestId, [FromBody] NotificationRequest request)
            {
                await Service.SendNotificationAsync(contestId, request);
                return CreateSuccessResult("Action Success");
            }

            [HttpGet("{contestId}/notification-history")]
            [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.ContestOrganizerAccess
               )]
            [ProducesResponseType(typeof(ActionResponse<List<NotificationHistoryResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetNotificationHistories(Guid contestId)
            {
                var result = await Service.GetNotificationHistoriesAsync(contestId);
                return CreateSuccessResult(result);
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
                return CreateSuccessResult(await Service.GetTotalContestsAsync());
            }

            [HttpGet("overview")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
            [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
            public async Task<IActionResult> GetOverview([FromQuery] int year)
            {
                var currentYear = DateTime.UtcNow.Year;
                if (year < 2024 || year > currentYear)
                {
                    return CreateFailResult($"Year must be between 2024 and {currentYear}.");
                }

                var result = await Service.GetOverviewAsync(year);
                return CreateSuccessResult(result);
            }
        }
    }
}