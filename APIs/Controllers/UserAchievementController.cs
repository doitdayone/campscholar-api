using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.UserAchievement;
using Core.ViewModels.Responses.UserAchievement;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/user-achievements")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class UserAchievementController : CRUDBaseController<UserAchievement, UserAchievementRequest, UserAchievementResponse, GetAllUserAchievementRequest, IUserAchievementService>
    {
        public UserAchievementController(ICoreProvider coreProvider, IUserAchievementService service)
            : base(coreProvider, service)
        {
        }

        [HttpGet("by-user/{userId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<List<UserAchievementResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var result = await Service.GetAchievementsByUserIdAsync(userId);
            return CreateSuccessResult(result);
        }
    }
}
