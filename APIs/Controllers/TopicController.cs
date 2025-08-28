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
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Requests.Topic;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Topic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/topics")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class TopicController : CRUDBaseController<Topic, TopicRequest, TopicResponse, GetAllTopicRequest, ITopicService>
    {
        private readonly IProblemService _problemService;

        public TopicController(ICoreProvider coreProvider, ITopicService service, IProblemService problemService) : base(coreProvider, service)
        {
            _problemService = problemService;
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<TopicResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            return CreateSuccessResult(await Service.GetTopicDetailsByIdAsync(id));
        }

        [HttpPut]
        [Authorize(
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
        Policy = ApiPolicy.InstructorWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<TopicResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> CreateOrUpdate([FromBody] TopicRequest entity)
        {
            return CreateSuccessResult(await Service.CreateOrUpdateAsync(entity));
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<TopicResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetAll(
             [FromQuery] GetAllTopicRequest request)
        {
            return await GetAllInternal(request);
        }

        [HttpDelete("{id}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorDeleteAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> DeActive(Guid id)
        {
            var isDeleted = await Service.DeActiveTopicAsync(id);
            if (isDeleted)
            {
                return CreateSuccessResult("Action Success");
            }
            return CreateFailResult("Topic could not be found or you are unable to delete this topic");
        }

        [HttpPost("{topicId}/import-problems")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorWriteAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<List<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ImportProblemsToTopic(Guid topicId, [FromBody] ImportProblemsRequest request)
        {
            var result = await _problemService.ImportProblemsToTopicAsync(topicId, request);
            return CreateSuccessResult(result);
        }

        [HttpDelete("{topicId}/remove-problem")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorWriteAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<List<ProblemResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> RemoveProblemFromTopic(Guid topicId, Guid problemId)
        {
            var result = await _problemService.RemoveProblemFromTopicAsync(topicId, problemId);

            if (result)
            {
                return CreateSuccessResult(result);
            }

            throw new DomainException($"Fail to delete problem id {problemId}", ErrorCode.BadRequest);
        }

        [HttpGet("by-instructor/{instructorId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorReadAccess
           )]
        [ProducesResponseType(typeof(ActionResponse<ListResult<TopicResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetTopicsByInstructor(Guid instructorId, [FromQuery] GetAllTopicRequest request)
        {
            var result = await Service.GetTopicsByInstructorAsync(instructorId, request);
            return CreateSuccessResult(result);
        }

        [HttpGet("assignable/{classroomId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<TopicResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAssignableTopics(Guid classroomId, [FromQuery] GetAllTopicRequest request)
        {
            var result = await Service.GetAssignableTopicsAsync(classroomId, request);
            return CreateSuccessResult(result);
        }
    }
}
