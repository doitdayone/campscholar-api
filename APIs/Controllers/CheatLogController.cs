using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.CheatLog;
using Core.ViewModels.Responses.CheatLog;
using Core.ViewModels.Responses.Classroom;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/cheatlogs")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class CheatLogController : CRUDBaseController<CheatLog, CheatLogRequest, CheatLogResponse, GetAllCheatLogRequest, ICheatLogService>
    {
        public CheatLogController(ICoreProvider coreProvider, ICheatLogService service) : base(coreProvider, service)
        {
        }

        [HttpPut]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.WriteAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<CheatLogResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> CreateOrUpdate([FromBody] CheatLogRequest entity)
        {
            if (entity != null)
            {
                var result = await Service.CreateOrUpdateAsync(entity);
                return CreateSuccessResult(result);
            }
            return CreateFailResult("Action Failed");
        }

        [HttpGet("cheat-list/{contestId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ClassroomResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetCheatLogsContest(Guid contestId)
        {
            try
            {
                var result = await Service.GetCheatLogsByContestAsync(contestId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { ex.Message });
            }
        }
    }
}
