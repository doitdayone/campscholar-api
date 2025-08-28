using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Collaboration;
using Core.ViewModels.Responses.Collaboration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/collaborations")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class CollaborationController : CRUDBaseController<Collaboration, CollaborationRequest, CollaborationResponse, GetAllCollaborationRequest, ICollaborationService>
    {
        public CollaborationController(ICoreProvider coreProvider, ICollaborationService service)
            : base(coreProvider, service)
        {
        }

        [HttpGet("by-contest/{contestId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<CollaborationResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllByContestId(Guid contestId)
        {
            var result = await Service.GetAllByContestIdAsync(contestId);
            return CreateSuccessResult(result);
        }


        [HttpGet("by-user/{userId}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(ActionResponse<ListResult<CollaborationResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllByUserId(Guid userId)
        {
            var result = await Service.GetAllByUserIdAsync(userId);
            return CreateSuccessResult(result);
        }


        [HttpDelete("{contestId}/{collaboratorId}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
                    Policy = ApiPolicy.InstructorDeleteAccess)]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteCollaboration(Guid contestId, Guid collaboratorId)
        {
            var isDeleted = await Service.DeleteCollaborationAsync(contestId, collaboratorId);
            if (isDeleted)
            {
                return CreateSuccessResult("Collaboration deleted successfully.");
            }
            return CreateFailResult("Collaboration not found or you do not have permission.");
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = ApiPolicy.InstructorWriteAccess)]
        [ProducesResponseType(typeof(ActionResponse<CollaborationResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> CreateCollaboration([FromBody] CollaborationRequest request)
        {
            var result = await Service.CreateCollaborationAsync(request);
            return CreateSuccessResult(result);
        }

    }
}
