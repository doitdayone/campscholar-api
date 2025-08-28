using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Classroom;
using Core.ViewModels.Responses.Classroom;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/classrooms")]
    [ApiController]
    public class ClassroomController : CRUDBaseController<Classroom, ClassroomRequest, ClassroomResponse, GetAllClassroomRequest, IClassroomService>
    {
        public ClassroomController(ICoreProvider coreProvider, IClassroomService service) : base(coreProvider, service)
        {
        }

        #region APIs for instructors
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ClassroomResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            return await GetByIdInternal(id);
        }

        [HttpGet("with-topics/{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ClassroomWithTopicsResponse?>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetClassroomWithTopicsById(Guid id)
        {
            return CreateSuccessResult(await Service.GetClassroomWithTopicsByIdAsync(id));
        }

        [HttpGet("with-students-performance/{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ClassroomWithStudentsPerfomanceResponse?>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetClassroomWithStudentsPerfomanceById(Guid id)
        {
            return CreateSuccessResult(await Service.GetClassroomWithStudentsPerfomanceByIdAsync(id));
        }

        [HttpPut]
        [Authorize(
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
        Policy = ApiPolicy.InstructorWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<ClassroomResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> CreateOrUpdate([FromBody] ClassroomRequest entity)
        {
            if (entity.Name != null && await Service.CheckNoDuplicateClassAsync(entity.Name))
            {
                var result = await Service.CreateOrUpdateAsync(entity);
                return CreateSuccessResult(result);
            }
            return CreateFailResult("Action Failed");
        }

        [HttpGet("student-list/{classroomId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<ClassroomResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllStudent(Guid classroomId)
        {
            try
            {
                var result = await Service.GetStudentsByClassAsync(classroomId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { ex.Message });
            }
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
            var isDeleted = await Service.DeActiveClassroomAsync(id);
            if (isDeleted)
            {
                return CreateSuccessResult("Action Success");
            }
            return CreateFailResult("Classroom could not be found or you are unable to delete this Classroom");
        }

        [HttpPost("import-students/{classroomId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ImportStudents(Guid classroomId, IFormFile studentsFile)
        {
            var result = await Service.ImportStudentsAsync(classroomId, studentsFile);
            return CreateSuccessResult(result);
        }

        [HttpDelete("remove-student/{classroomId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> RemoveStudent(Guid classroomId, Guid studentId)
        {
            var result = await Service.RemoveStudentsAsync(classroomId, studentId);
            return CreateSuccessResult(result);
        }

        [HttpGet("preview-list-by-instructor")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<List<ClassroomPreviewResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetClassroomPreviewsByInstructor(Guid instructorId)
        {
            try
            {
                var result = await Service.GetAllClassroomPreviewsByInstructorAsync(instructorId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{classroomId}/student-progress/{studentId}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorReadAccess
        )]
        [ProducesResponseType(typeof(StudentTopicProgressResponse), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetStudentProgress(Guid classroomId, Guid studentId)
        {
            var result = await Service.GetStudentProgressByClassroomAsync(classroomId, studentId);
            return Ok(result);
        }

        [HttpGet("{classroomId}/topic-progress")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorReadAccess
        )]
        [ProducesResponseType(typeof(List<TopicProgressResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetTopicProgressByClassroom(Guid classroomId)
        {
            var result = await Service.GetTopicProgressByClassroomAsync(classroomId);
            return Ok(result);
        }

        [HttpGet("{classroomId}/export-scores")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.InstructorReadAccess
        )]
        [ProducesResponseType(typeof(FileContentResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ExportClassroomScores(Guid classroomId)
        {
            var classroom = await Service.GetByIdAsync(classroomId);
            if (classroom == null)
            {
                return NotFound("Classroom not found.");
            }

            var fileBytes = await Service.GetClassroomScoresAsync(classroomId, classroom.Name!);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{classroom.Name}_Scores.xlsx");
        }

        #endregion

        #region APIs for students
        [HttpGet("preview-list-by-student")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<List<ClassroomPreviewResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetClassroomPreviewsByStudent(Guid studentId)
        {
            try
            {
                var result = await Service.GetAllClassroomPreviewsByStudentAsync(studentId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("topic-list-by-student/{classroomId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<List<StudentTopicListResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetTopicListByStudent(Guid classroomId, [FromQuery] Guid studentId)
        {
            try
            {
                var result = await Service.GetStudentTopicListAsync(classroomId, studentId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region For both roles (Instructor and Student)
        [HttpGet("leaderboard/{classroomId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<List<ClassroomLeaderboardResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetLeaderboard(Guid classroomId)
        {
            try
            {
                var result = await Service.GetClassroomLeaderboardAsync(classroomId);
                return CreateSuccessResult(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region APIs for Admin
        [HttpGet("total")]
        [Authorize(
            AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
            Policy = ApiPolicy.AdminReadAccess
            )]
        [ProducesResponseType(typeof(ActionResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetTotalSubmissionHistories()
        {
            return CreateSuccessResult(await Service.GetTotalClassroomsAsync());
        }


        #endregion
    }
}