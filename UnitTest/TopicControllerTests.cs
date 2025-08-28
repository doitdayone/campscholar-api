using APIs.Controllers;
using AutoMapper;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Requests.Topic;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Topic;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace UnitTest
{
    [TestFixture]
    public class TopicControllerTests
    {
        private Mock<ITopicService> _mockService;
        private Mock<IProblemService> _mockProblemService;
        private Mock<ICoreProvider> _mockProvider;
        private TopicController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<ITopicService>();
            _mockProblemService = new Mock<IProblemService>();
            _mockProvider = new Mock<ICoreProvider>();
            _mockProvider.Setup(p => p.Mapper).Returns(new Mock<IMapper>().Object);
            _controller = new TopicController(_mockProvider.Object, _mockService.Object, _mockProblemService.Object);
        }

        [Test]
        public async Task GetAllTopics_Success_ReturnsOk()
        {
            var request = new GetAllTopicRequest { PageSize = 10, PageIndex = 1 };
            var topicEntities = new List<Topic>
            {
                new Topic
                {
                    AuthorId = Guid.NewGuid(),
                    Name = "Test Topic"
                }
            };
            _mockService.Setup(service => service.ListAsync(request)).ReturnsAsync(new ListResult<Topic>(topicEntities));
            var result = await _controller.GetAll(request);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task GetAllTopics_InvalidPaginationParameter_ReturnsBadRequest()
        {
            var request = new GetAllTopicRequest { PageSize = -1, PageIndex = 1 };
            _mockService
                .Setup(service => service.ListAsync(request))
                .ThrowsAsync(new InvalidOperationException("Invalid pagination parameters"));
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.GetAll(request));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Invalid pagination parameters"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task DeActiveTopic_Success_ReturnsOk()
        {
            var topicId = Guid.NewGuid();
            _mockService.Setup(service => service.DeActiveTopicAsync(topicId)).ReturnsAsync(true);
            var result = await _controller.DeActive(topicId);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public async Task DeActiveTopic_InvalidTopicId_ReturnsBadRequest()
        {
            var topicId = Guid.NewGuid();
            _mockService
                .Setup(service => service.DeActiveTopicAsync(topicId))
                .ReturnsAsync(false);
            var result = await _controller.DeActive(topicId);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
        }


        [Test]
        public async Task CreateOrUpdateTopic_Success_ReturnsOk()
        {
            var topicRequest = new TopicRequest
            {
                Name = "New Topic"
            };

            var topicResponse = new TopicResponse
            {
                Id = Guid.NewGuid(),
                Name = "New Topic"
            };

            _mockService.Setup(service => service.CreateOrUpdateAsync(topicRequest)).ReturnsAsync(topicResponse);
            var result = await _controller.CreateOrUpdate(topicRequest);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task CreateOrUpdateTopic_InvalidTopicName_ThrowsInvalidOperationException()
        {
            var topicRequest = new TopicRequest
            {
                Name = ""
            };
            _mockService
                .Setup(service => service.CreateOrUpdateAsync(topicRequest))
                .ThrowsAsync(new InvalidOperationException("Invalid topic data"));
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.CreateOrUpdate(topicRequest));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Invalid topic data"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task ImportProblemsToTopic_Success_ReturnsProblemList()
        {
            var topicId = Guid.NewGuid();
            var request = new ImportProblemsRequest
            {
                Problems = [
                        new ProblemToImport {
                            Id = Guid.NewGuid(),
                            Point = 10
                        },
                        new ProblemToImport {
                            Id = Guid.NewGuid(),
                            Point = 90
                        },
                    ]
            };

            _mockProblemService.Setup(service => service.ImportProblemsToTopicAsync(topicId, request)).ReturnsAsync([
                    new ProblemResponse
                    {
                        Id = Guid.NewGuid(),
                        Name = "Problem 1",
                        Point = 10
                    },
                    new ProblemResponse
                    {
                        Id = Guid.NewGuid(),
                        Name = "Problem 2",
                        Point = 90
                    },
                ]);

            var result = await _controller.ImportProblemsToTopic(topicId, request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<List<ProblemResponse>>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<List<ProblemResponse>>;
            Assert.IsNotNull(actionResponse);
            Assert.That(actionResponse.Result.Count, Is.EqualTo(request.Problems.Count));
        }

        [Test]
        public async Task RemoveProblemFromTopic_Success_ReturnsOk()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var problemId = Guid.NewGuid();

            _mockProblemService.Setup(service => service.RemoveProblemFromTopicAsync(topicId, problemId))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.RemoveProblemFromTopic(topicId, problemId);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            var response = okResult.Value as ActionResponse<bool>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo(true));
        }

        [Test]
        public void RemoveProblemFromTopic_Failure_ThrowsDomainException()
        {
            // Arrange
            var topicId = Guid.NewGuid();
            var problemId = Guid.NewGuid();

            _mockProblemService.Setup(service => service.RemoveProblemFromTopicAsync(topicId, problemId))
                .ReturnsAsync(false);

            // Act & Assert
            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                await _controller.RemoveProblemFromTopic(topicId, problemId));

            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain($"Fail to delete problem id {problemId}"));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
        }

        [Test]
        public async Task GetTopicsByInstructor_Success_ReturnsOk()
        {
            // Arrange
            var instructorId = Guid.NewGuid();
            var request = new GetAllTopicRequest { PageSize = 10, PageIndex = 1 };
            var expectedResult = new ListResult<TopicResponse>(new List<TopicResponse>
            {
                new TopicResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Instructor Topic 1"
                },
                new TopicResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Instructor Topic 2"
                }
            });

            _mockService.Setup(service => service.GetTopicsByInstructorAsync(instructorId, request))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetTopicsByInstructor(instructorId, request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            var response = okResult.Value as ActionResponse<ListResult<TopicResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Items.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetAssignableTopics_Success_ReturnsOk()
        {
            // Arrange
            var classroomId = Guid.NewGuid();
            var request = new GetAllTopicRequest { PageSize = 10, PageIndex = 1 };
            var expectedResult = new ListResult<TopicResponse>(new List<TopicResponse>
            {
                new TopicResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Assignable Topic 1"
                },
                new TopicResponse
                {
                    Id = Guid.NewGuid(),
                    Name = "Assignable Topic 2"
                }
            });

            _mockService.Setup(service => service.GetAssignableTopicsAsync(classroomId, request))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.GetAssignableTopics(classroomId, request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            var response = okResult.Value as ActionResponse<ListResult<TopicResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Items.Count(), Is.EqualTo(2));
        }
    }
}
