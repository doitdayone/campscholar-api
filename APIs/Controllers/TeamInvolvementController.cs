using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Identity.Interfaces;
using Core.Services;
using Core.ViewModels.Requests.TeamInvolvement;
using Core.ViewModels.Responses.TeamInvolvement;
using Duende.IdentityServer.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/team-involvements")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TeamInvolvementController : CRUDBaseController<TeamInvolvement, TeamInvolvementRequest, TeamInvolvementResponse, GetAllTeamInvolvementRequest, ITeamInvolvementService>
    {
        private readonly IIdentityService _identityService;
        public TeamInvolvementController(ICoreProvider coreProvider,
            ITeamInvolvementService service,
            IIdentityService identityService)
            : base(coreProvider, service)
        {
            _identityService = identityService;
        }

        [HttpGet("invitations")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(ActionResponse<List<TeamInvolvementResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetPendingInvitations()
        {
            try
            {
                var userId = IdentityProvider.Identity.UserId;
                var invitations = await Service.GetPendingInvitationsAsync(userId);

                return CreateSuccessResult(invitations);
            }
            catch (DomainException ex)
            {
                return CreateFailResult(ex.Message);
            }
        }

        [HttpPut]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<TeamInvolvementResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Invite([FromBody] TeamInvolvementRequest request)
        {
            try
            {
                if (await Service.CheckIsLeaderAsync(request.TeamId) == false)
                {
                    throw new DomainException("You are not authorized to perform this action.", ErrorCode.UnAuthorized);
                }

                if (request.MemberCode.IsNullOrEmpty())
                {
                    throw new DomainException("No Code", ErrorCode.BadRequest);
                }

                var member = _identityService.FindUserAsync(new Core.ViewModels.Requests.User.FindUserRequest(request.MemberCode));
                if (member == null)
                    throw new DomainException("Code Invalid", ErrorCode.BadRequest);


                request.MemberId = (await member)!.Id;

                if (await Service.IsUserParticipatedAsync(request))
                    throw new DomainException("User particpated in this contest", ErrorCode.BadRequest);

                await Service.CheckNoDuplicateMemberIdAsync(request.TeamId, request.MemberId);

                var result = await CreateOrUpdateInternal(request);
                await Service.SendNotificationToTargetMember(request.TeamId, request.MemberId, "Invite To Team", $"You are invited to a new team.");
                return result;
            }
            catch (DomainException ex)
            {
                return CreateFailResult(ex.Message);
            }
        }

        [HttpPut("accept")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.UpdateAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> AcceptInvitation([FromBody] TeamInvolvementRequest request)
        {
            await Service.AcceptAsync(request);
            return CreateSuccessResult("Invitation accepted.");
        }

        [HttpPut("decline")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.UpdateAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeclineInvitation([FromBody] TeamInvolvementRequest requestg)
        {
            await Service.DeclineAsync(requestg);
            return CreateSuccessResult("Invitation declined.");
        }

        [HttpDelete("kick")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.DeleteAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> KickMember([FromBody] TeamInvolvementRequest request)
        {
            if (!await Service.CheckIsLeaderAsync(request.TeamId))
            {
                return CreateFailResult("You are not authorized to perform this action.");
            }

            bool result = await Service.DeleteTeamInvolvementAsync(request);

            if (result == false)
            {
                return CreateFailResult("Kick Failed");
            }
            return CreateSuccessResult("Kick Success");
        }

        [HttpDelete("leave")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.DeleteAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> LeaveTeam([FromBody] TeamInvolvementRequest request)
        {
            if (request.MemberId != IdentityProvider.Identity.UserId)
            {
                return CreateFailResult("Not authorize");
            }

            if (await Service.CheckIsLeaderAsync(request.TeamId))
            {
                return CreateFailResult("You are leader who weren't allowed to leave");
            }

            bool result = await Service.DeleteTeamInvolvementAsync(request);

            if (result == false)
            {
                return CreateFailResult("Leave Failed");
            }
            return CreateSuccessResult("Leave Success");
        }
    }
}