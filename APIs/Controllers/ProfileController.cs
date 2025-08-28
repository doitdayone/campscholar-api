using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/profile")]
    [ApiController]
    [ApiVersion("1.0")]
    public class ProfileController : ApiControllerBase
    {
        private readonly IUserService _userService;
        public ProfileController(ICoreProvider coreProvider, IUserService userService) : base(coreProvider)
        {
            _userService = userService;
        }

        [HttpGet("{id:guid}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(ActionResponse<UserResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            return CreateSuccessResult(result);
        }

        [HttpPut("update-profile")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.CommonUserAccess
            )]
        [ProducesResponseType(typeof(ActionResponse<UserProfileResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateUserProfile(Guid userId, [FromForm] UpdateUserProfileRequest request)
        {
            var loggedInUserId = User.FindFirst("USER_ID")?.Value;

            if (loggedInUserId == null || loggedInUserId != userId.ToString())
            {
                return CreateFailResult("Unauthorized user.");
            }

            var result = await _userService.UpdateUserProfileAsync(userId, request);
            return CreateSuccessResult(result);
        }

        [HttpGet("total-users")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
        [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetTotalUsers()
        {
            return CreateSuccessResult(await _userService.GetTotalUsersAsync());
        }

        [HttpGet("top-instructors")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = ApiPolicy.AdminReadAccess)]
        [ProducesResponseType(typeof(ActionResponse<List<TopInstructorResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTopInstructors([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (from > to) return CreateFailResult("Invalid date range.");
            return CreateSuccessResult(await _userService.GetTopInstructorsAsync(from.ToUniversalTime(), to.ToUniversalTime()));
        }
    }
}
