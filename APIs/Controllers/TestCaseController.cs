using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Requests.TestCase;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.TestCase;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APis.Controllers
{
    namespace APis.Controllers
    {
        [Route("api/testcases")]
        [ApiController]
        [ApiExplorerSettings(IgnoreApi = false)]
        public class TestCaseController : CRUDBaseController<TestCase, TestCaseRequest, TestCaseResponse, GetAllTestCaseRequest, ITestCaseService>
        {
            public TestCaseController(ICoreProvider coreProvider, ITestCaseService service) : base(coreProvider, service)
            {
            }

            [HttpGet("{id}")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<TestCaseResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetById(Guid id)
            {
                return await GetByIdInternal(id);
            }

            [HttpGet]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ListResult<TestCaseResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAll(
             [FromQuery] GetAllTestCaseRequest request)
            {
                return await GetAllInternal(request);
            }

            [HttpGet("public-by-problem")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ListResult<TestCaseResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAllPublicByProblem([FromQuery] Guid problemId)
            {
                var result = await Service.GetPublicTestCasesByProblemAsync(problemId);
                return CreateSuccessResult(result);
            }

            [HttpGet("all-by-problem")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<ListResult<TestCaseResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> GetAllByProblem([FromQuery] Guid problemId)
            {
                var result = await Service.GetTestCasesByProblemAsync(problemId);
                return CreateSuccessResult(result);
            }

            [HttpDelete("{id}")]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.InstructorDeleteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<ListResult<TestCaseResponse>>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> Delete(Guid id)
            {
                var isDeleted = await Service.DeActiveTestCaseAsync(id);
                if (isDeleted)
                {
                    return CreateSuccessResult("Action Success");
                }
                return CreateSuccessResult("Action Failed");
            }

            [HttpPut]
            [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.InstructorWriteAccess
            )]
            [ProducesResponseType(typeof(ActionResponse<TestCaseResponse>), (int)HttpStatusCode.OK)]
            [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
            public virtual async Task<IActionResult> CreateOrUpdate([FromBody] TestCaseRequest entity)
            {
                var result = await Service.CreateOrUpdateTestCaseAsync(entity);
                return CreateSuccessResult(result);
            }

            [HttpPost("generate-main-resource")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<MainGenerateResponse>), (int)HttpStatusCode.OK)]
            public async Task<IActionResult> GenerateMainResource([FromBody] TestCaseGenerateRequest request)
            {
                var result = await Service.GenerateMainResourceAsync(request.ProblemId, request.ProblemDescription);
                return CreateSuccessResult(result);
            }

            [HttpPost("generate-testcase-spec")]
            [AllowAnonymous]
            [ProducesResponseType(typeof(ActionResponse<SpecGenerateResponse>), (int)HttpStatusCode.OK)]
            public async Task<IActionResult> GenerateTestCaseSpec([FromBody] TestCaseGenerateRequest request)
            {
                var result = await Service.GenerateTestCaseSpecAsync(
                    request.ProblemId.ToString(),
                    request.ProblemDescription,
                    request.MainSolution,
                    request.NumberOfTestCases,
                    request.ExistingTestCases
                );

                return CreateSuccessResult(result);
            }

        }
    }
}