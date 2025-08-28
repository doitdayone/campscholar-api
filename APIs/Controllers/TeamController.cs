using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Team;
using Core.ViewModels.Responses.Team;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APis.Controllers
{
    namespace APis.Controllers
    {
        [Route("api/teams")]
        [ApiController]
        [ApiExplorerSettings(IgnoreApi = false)]
        public class TeamController : CRUDBaseController<Team, TeamRequest, TeamResponse, GetAllTeamRequest, ITeamService>
        {
            public TeamController(ICoreProvider coreProvider, ITeamService service) : base(coreProvider, service)
            {
            }

            [HttpGet("{id}")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<TeamResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetById(Guid id)
            {
                return await GetByIdInternal(id);
            }

            [HttpGet]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ListResult<TeamResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAll([FromQuery] GetAllTeamRequest request)
            {
                return await GetAllInternal(request);
            }

            [HttpGet("available-users")]
            [Authorize(
                AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
                 Policy = ApiPolicy.ReadAccess
                )]
            [ProducesResponseType(typeof(ActionResponse<List<UserPreviewInfoResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAvailableUsersToInvite([FromQuery] Guid teamId, [FromQuery] string? searchKeyword)
            {
                var result = await Service.GetAvailableUsersToInvite(teamId, searchKeyword);
                return CreateSuccessResult(result);
            }

            [HttpGet("student")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
            [ProducesResponseType(typeof(ActionResponse<List<TeamResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetTeamsForCurrentUser()
            {
                var userId = IdentityProvider.Identity.UserId;

                if (userId == Guid.Empty)
                {
                    return CreateFailResult("User not found.");
                }

                var teams = await Service.GetTeamsByCurrentUserAsync(userId);

                return CreateSuccessResult(teams);
            }

            [HttpGet("contest/{contestId}")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
            [ProducesResponseType(typeof(ActionResponse<TeamResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> GetTeamForContest(Guid contestId)
            {
                var userId = IdentityProvider.Identity.UserId;

                if (userId == Guid.Empty)
                {
                    return CreateFailResult("User not found.");
                }

                var team = await Service.GetTeamForContestAsync(userId, contestId);

                return CreateSuccessResult(team);
            }

            [HttpPut("contest")]
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public async Task<IActionResult> RegisterContest(RegisterContestRequest request)
            {
                var result = await Service.RegisterContestAsync(request);

                return CreateSuccessResult(result);
            }


            [HttpPut]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<TeamResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> CreateOrUpdate([FromBody] TeamRequest entity)
            {
                var id = await Service.CreateOrUpdateTeamAsync(entity);
                return CreateSuccessResult(id);
            }

            [HttpDelete("{id}")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.DeleteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> Delete(Guid id)
            {
                var isDeleted = await Service.DeleteTeamAsync(id);
                if (isDeleted)
                {
                    return CreateSuccessResult("Action Success");
                }
                return CreateFailResult("Team could not be found or you are unable to delete this team");
            }
        }
    }
}