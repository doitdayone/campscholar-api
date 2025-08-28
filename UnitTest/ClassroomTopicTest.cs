using APIs.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Services;
using Core.ViewModels.Requests.ClassroomTopic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTest
{
    [TestFixture]
    public class ClassroomTopicControllerTests
    {
        private Mock<IClassroomTopicService> _mockService;
        private Mock<ICoreProvider> _mockProvider;
        private ClassroomTopicController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IClassroomTopicService>();
            _mockProvider = new Mock<ICoreProvider>();
            _controller = new ClassroomTopicController(_mockProvider.Object, _mockService.Object);
        }

        [Test]
        public async Task AssignTopicToClassroom_ValidRequest_ReturnsSuccess()
        {
            var classroomId = Guid.NewGuid();
            var topicsToAssign = new AssignTopicToClassroomRequest
            {
                TopicIds = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            };

            _mockService.Setup(s => s.AssignTopicToClassroomAsync(classroomId, topicsToAssign)).Returns(Task.CompletedTask);

            var result = await _controller.AssignTopicToClassroom(classroomId, topicsToAssign);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<string>>(okResult.Value);
            var response = okResult.Value as ActionResponse<string>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo("Action Success"));
        }

        [Test]
        public Task AssignTopicToClassroom_InvalidTopicId_ThrowsException()
        {
            var classroomId = Guid.NewGuid();
            var topicsToAssign = new AssignTopicToClassroomRequest
            {
                TopicIds = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            };

            _mockService.Setup(s => s.AssignTopicToClassroomAsync(classroomId, topicsToAssign))
                        .ThrowsAsync(new DomainException("There are topics that do not exist!", ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                          await _controller.AssignTopicToClassroom(classroomId, topicsToAssign));
            Assert.IsNotNull(ex);
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
            return Task.CompletedTask;
        }

        [Test]
        public Task AssignTopicToClassroom_UnAuthorized_ThrowsException()
        {
            var classroomId = Guid.NewGuid();
            var topicsToAssign = new AssignTopicToClassroomRequest
            {
                TopicIds = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            };

            _mockService.Setup(s => s.AssignTopicToClassroomAsync(classroomId, topicsToAssign))
                        .ThrowsAsync(new DomainException("You are not owner of this topic/classroom", ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                          await _controller.AssignTopicToClassroom(classroomId, topicsToAssign));
            Assert.IsNotNull(ex);
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
            return Task.CompletedTask;
        }

        [Test]
        public async Task DeActive_ValidId_ReturnsSuccess()
        {
            var classroomId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            _mockService.Setup(s => s.RemoveClassroomFromTopicAsync(classroomId, topicId)).ReturnsAsync(true);

            var result = await _controller.RemoveTopicFromClassroom(classroomId, topicId);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<string>>(okResult.Value);
            var response = okResult.Value as ActionResponse<string>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo("Action Success"));
        }
        [Test]
        public async Task DeActive_InvalidId_ReturnsFailureMessage()
        {
            var classroomId = Guid.NewGuid();
            var topicId = Guid.NewGuid();
            _mockService.Setup(s => s.RemoveClassroomFromTopicAsync(classroomId, topicId)).ReturnsAsync(false);

            var result = await _controller.RemoveTopicFromClassroom(classroomId, topicId);

            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var okResult = result as BadRequestObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<FailActionResponse>(okResult.Value);
            var response = okResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("Topic could not be found or you are unable to delete this Topic in Classroom"));
        }
    }
}
