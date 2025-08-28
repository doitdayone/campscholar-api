using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.ClassroomTopic;
using Core.ViewModels.Responses.ClassroomTopic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/classroomtopics")]
    [ApiController]
    public class ClassroomTopicController : CRUDBaseController<ClassroomTopic, ClassroomTopicRequest, ClassroomTopicResponse, GetAllClassroomTopicRequest, IClassroomTopicService>
    {
        public ClassroomTopicController(ICoreProvider coreProvider, IClassroomTopicService service) : base(coreProvider, service)
        {
        }

        [HttpPost("assign-topic-to-classroom/{classroomId}")]
        [Authorize(
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
        Policy = ApiPolicy.InstructorWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> AssignTopicToClassroom(Guid classroomId, [FromBody] AssignTopicToClassroomRequest request)
        {
            await Service.AssignTopicToClassroomAsync(classroomId, request);
            return CreateSuccessResult("Action Success");
        }

        [HttpDelete("remove-topic-from-classroom/{classroomId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorDeleteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> RemoveTopicFromClassroom(Guid classroomId, [FromQuery] Guid topicId)
        {
            var isDeleted = await Service.RemoveClassroomFromTopicAsync(classroomId, topicId);
            if (isDeleted)
            {
                return CreateSuccessResult("Action Success");
            }
            return CreateFailResult("Topic could not be found or you are unable to delete this Topic in Classroom");
        }
    }
}
