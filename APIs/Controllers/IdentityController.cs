using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Identity.Constants.Authorization;
using Core.Identity.Interfaces;
using Core.ViewModels.Requests.Identity;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Identity;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers;

[ApiController]
[Route("api/identity")]
[ApiVersion("1.0")]
[Authorize(
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
    )]
public class IdentityController : ApiControllerBase
{
    private readonly IIdentityService _identityService;

    public IdentityController(ICoreProvider coreProvider, IIdentityService identityService) : base(coreProvider)
    {
        _identityService = identityService;
    }

    [HttpPost("register")]
    [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.AdminWriteAccess
           )]
    [ProducesResponseType(typeof(ActionResponse<UserResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateUserAsnyc(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _identityService.CreateUserAsync(request);

        return CreateSuccessResult(result);
    }

    [HttpPost("register-auto-excel")]
    [Authorize(
               AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
               Policy = ApiPolicy.AdminWriteAccess
           )]
    [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public virtual async Task<IActionResult> CreateUsersFromExcelFileAsync(IFormFile file)
    {
        var result = await _identityService.CreateUsersFromExcelFileAsync(file);
        return CreateSuccessResult(result);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ActionResponse<LoginResponse>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> LoginAsync(
    [FromBody] LoginRequest request,
    CancellationToken cancellationToken = default)
    {
        var result = await _identityService.LoginAsync(request);

        return CreateSuccessResult(result);
    }

    [AllowAnonymous]
    [HttpPost("generate-reset-password-token")]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GenerateResetPasswordToken(
        EmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _identityService.GenerateResetPasswordTokenAsync(request.Email);
        return CreateSuccessResult(result);
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _identityService.ResetPasswordAsync(request);

        return CreateSuccessResult(result);
    }

    [AllowAnonymous]
    [HttpPost("verify-mail")]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> VerifyMail(
        EmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _identityService.GenerateEmailVerificationTokenAsync(request.Email);

        return CreateSuccessResult(result);
    }

    [HttpGet("accounts")]
    [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetAccounts([FromQuery] GetAllAccountRequest request)
    {
        var result = await _identityService.GetUsersAsync(request);
        return CreateSuccessResult(result);
    }

    [HttpPut("accounts")]
    [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminUpdateAccess
            )]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> DeActiveUser(FindUserRequest request)
    {
        var result = await _identityService.DeActiveUserAsync(request);
        return CreateSuccessResult(result);
    }

    [HttpPut("restore")]
    [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminUpdateAccess
            )]
    [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> RestoreUser(FindUserRequest request)
    {
        var result = await _identityService.RestoreUserAsync(request);
        return CreateSuccessResult(result);
    }
}