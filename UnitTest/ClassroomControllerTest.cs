using APIs.Controllers;
using AutoMapper;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Classroom;
using Core.ViewModels.Responses.Classroom;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace UnitTest
{
    [TestFixture]
    public class ClassroomControllerTests
    {
        private Mock<IClassroomService> _mockService;
        private Mock<ICoreProvider> _mockProvider;
        private ClassroomController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IClassroomService>();
            _mockProvider = new Mock<ICoreProvider>();
            _mockProvider.Setup(p => p.Mapper).Returns(new Mock<IMapper>().Object);
            _controller = new ClassroomController(_mockProvider.Object, _mockService.Object);
        }

        [Test]
        public async Task GetById_Success_ReturnsOk()
        {
            var classroomId = Guid.NewGuid();
            var classroomEntity = new Core.Entities.Classroom { Name = "Math Class" };

            _mockService.Setup(service => service.GetByIdAsync(classroomId)).ReturnsAsync(classroomEntity);

            var result = await _controller.GetById(classroomId);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult!.Value);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task GetById_NotFound_ThrowsInvalidOperationException()
        {
            var classroomId = Guid.NewGuid();
            _mockService
                .Setup(service => service.GetByIdAsync(classroomId))
                .ThrowsAsync(new InvalidOperationException("Classroom not found"));

            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.GetById(classroomId));

            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Classroom not found"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task CreateOrUpdate_Success_ReturnsOk()
        {
            var classroomRequest = new ClassroomRequest { Name = "Science Class" };

            _mockService.Setup(service => service.CheckNoDuplicateClassAsync(classroomRequest.Name))
                        .ReturnsAsync(true);
            _mockService.Setup(service => service.CreateOrUpdateAsync(classroomRequest))
                        .ReturnsAsync(Guid.NewGuid);

            var result = await _controller.CreateOrUpdate(classroomRequest);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public async Task CreateOrUpdate_DuplicateClass_ReturnsBadRequest()
        {
            var classroomRequest = new ClassroomRequest { Name = "Duplicate Class" };

            _mockService.Setup(service => service.CheckNoDuplicateClassAsync(classroomRequest.Name))
                        .ReturnsAsync(false);

            var result = await _controller.CreateOrUpdate(classroomRequest);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
        }

        [Test]
        public async Task DeActive_Success_ReturnsOk()
        {
            var classroomId = Guid.NewGuid();
            _mockService.Setup(service => service.DeActiveClassroomAsync(classroomId)).ReturnsAsync(true);

            var result = await _controller.DeActive(classroomId);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public async Task DeActive_InvalidId_ReturnsBadRequest()
        {
            var classroomId = Guid.NewGuid();
            _mockService.Setup(service => service.DeActiveClassroomAsync(classroomId)).ReturnsAsync(false);

            var result = await _controller.DeActive(classroomId);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
        }

        [Test]
        public async Task GetAllStudentInClassroom_Success_ReturnsOk()
        {
            var classroomId = Guid.NewGuid();
            var students = new List<StudentResponse>
            {
                new StudentResponse { StudentId = Guid.NewGuid(), StudentName = "John Doe", StudentCode = "ST123", DateJoinClass = DateTime.UtcNow, NumberOfDoneProblem = 5 },
                new StudentResponse { StudentId = Guid.NewGuid(), StudentName = "Jane Doe", StudentCode = "ST456", DateJoinClass = DateTime.UtcNow, NumberOfDoneProblem = 3 }
            };

            _mockService.Setup(service => service.GetStudentsByClassAsync(classroomId))
                        .ReturnsAsync(students);

            var result = await _controller.GetAllStudent(classroomId);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.IsNotNull(okResult.Value);
        }

        [Test]
        public async Task GetAllStudentInClassroom_NotFound_ReturnsBadRequest()
        {
            var classroomId = Guid.NewGuid();

            _mockService.Setup(service => service.GetStudentsByClassAsync(classroomId))
                        .ThrowsAsync(new DomainException("Classroom not found"));

            var result = await _controller.GetAllStudent(classroomId);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.IsNotNull(badRequestResult.Value);
            Assert.That(badRequestResult.Value.ToString(), Does.Contain("Classroom not found"));
        }

        [Test]
        public async Task GetAllClassDetailByInstructorAsync_Success_ReturnsList()
        {
            var instructorId = Guid.NewGuid();
            var classrooms = new List<ClassroomPreviewResponse>
        {
            new ClassroomPreviewResponse
            {
                Id = Guid.NewGuid(),
                Name = "Math 101",
                Semester = "2024",
                StartDate = DateTime.UtcNow,
                TotalStudent = 30,
                NumberOfTopic = 5,
                Progress = 75.0,
                InstructorName = "John Doe",
                TotalProblem = 10
            }
        };

            _mockService.Setup(service => service.GetAllClassroomPreviewsByInstructorAsync(instructorId))
                .ReturnsAsync(classrooms);

            var result = await _mockService.Object.GetAllClassroomPreviewsByInstructorAsync(instructorId);

            Assert.IsNotNull(result);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result.First().Name, Is.EqualTo("Math 101"));
        }

        [Test]
        public async Task GetAllClassDetailByStudentAsync_Success_ReturnsList()
        {
            var studentId = Guid.NewGuid();
            var classrooms = new List<ClassroomPreviewResponse>
        {
            new ClassroomPreviewResponse
            {
                Id = Guid.NewGuid(),
                Name = "Physics 202",
                Semester = "2024",
                StartDate = DateTime.UtcNow,
                TotalStudent = 25,
                NumberOfTopic = 6,
                Progress = 80.0,
                InstructorName = "Jane Doe",
                TotalProblem = 12
            }
        };

            _mockService.Setup(service => service.GetAllClassroomPreviewsByStudentAsync(studentId))
                .ReturnsAsync(classrooms);

            var result = await _mockService.Object.GetAllClassroomPreviewsByStudentAsync(studentId);

            Assert.IsNotNull(result);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result.First().Name, Is.EqualTo("Physics 202"));
        }

        [Test]
        public void GetAllClassDetailByInstructorAsync_NotFound_ThrowsException()
        {
            var instructorId = Guid.NewGuid();
            _mockService.Setup(service => service.GetAllClassroomPreviewsByInstructorAsync(instructorId))
                .ThrowsAsync(new DomainException("Error retrieving class details"));

            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                await _mockService.Object.GetAllClassroomPreviewsByInstructorAsync(instructorId));

            Assert.That(ex.Message, Is.EqualTo("Error retrieving class details"));
        }

        [Test]
        public void GetAllClassDetailByStudentAsync_NotFound_ThrowsException()
        {
            var studentId = Guid.NewGuid();
            _mockService.Setup(service => service.GetAllClassroomPreviewsByStudentAsync(studentId))
                .ThrowsAsync(new DomainException("Error retrieving class details"));

            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                await _mockService.Object.GetAllClassroomPreviewsByStudentAsync(studentId));

            Assert.That(ex.Message, Is.EqualTo("Error retrieving class details"));
        }

        [Test]
        public async Task GetClassroomLeaderboard_Success_ReturnsOk()
        {
            // Arrange
            var classroomId = Guid.NewGuid();
            var leaderboardData = new List<ClassroomLeaderboardResponse>
    {
        new ClassroomLeaderboardResponse { Rank = 1, StudentName = "Alice", ProblemsSolved = "30/88", Score = 1000 },
        new ClassroomLeaderboardResponse { Rank = 2, StudentName = "Bob", ProblemsSolved = "28/88", Score = 925 }
    };

            var actionResponse = new ActionResponse<List<ClassroomLeaderboardResponse>> { Result = leaderboardData };

            _mockService.Setup(service => service.GetClassroomLeaderboardAsync(classroomId))
                        .ReturnsAsync(leaderboardData);

            var result = await _controller.GetLeaderboard(classroomId) as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.That(result!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.IsNotNull(result.Value);

            var actionResult = result.Value as ActionResponse<List<ClassroomLeaderboardResponse>>;
            Assert.IsNotNull(actionResult);
            Assert.IsNotNull(actionResult!.Result);

            var returnedData = actionResult.Result;
            Assert.That(returnedData.Count, Is.EqualTo(2));
            Assert.That(returnedData[0].ProblemsSolved, Is.EqualTo("30/88"));
        }

        [Test]
        public async Task GetClassroomLeaderboard_NotFound_ReturnsBadRequest()
        {
            var classroomId = Guid.NewGuid();

            _mockService.Setup(service => service.GetClassroomLeaderboardAsync(classroomId))
                        .ThrowsAsync(new DomainException("Classroom not found"));

            var result = await _controller.GetLeaderboard(classroomId);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.IsNotNull(badRequestResult.Value);
            Assert.That(badRequestResult.Value.ToString(), Does.Contain("Classroom not found"));
        }

        [Test]
        public async Task GetStudentTopicProgress_Success_ReturnsOk()
        {
            var studentId = Guid.NewGuid();
            var classroomId = Guid.NewGuid();

            var mockTopics = new List<StudentTopicListResponse>
            {
                new StudentTopicListResponse
                {
                    TopicId = Guid.NewGuid(),
                    TopicName = "Arrays and Strings",
                    SolvedProblems = 15,
                    TotalProblems = 15,
                    ProgressPercentage = 100.0,
                    AverageDifficulty = "Medium",
                    Problems = new List<TopicProblemResponse>
                    {
                        new TopicProblemResponse { ProblemId = Guid.NewGuid(), ProblemName = "Sum of Two Numbers", Difficulty = DifficultyLevel.Easy, ResolvedStatus = ResolvedStatus.Solved },
                        new TopicProblemResponse { ProblemId = Guid.NewGuid(), ProblemName = "Find the Missing Number", Difficulty = DifficultyLevel.Medium, ResolvedStatus = ResolvedStatus.Solved}
                    }
                },
                new StudentTopicListResponse
                {
                    TopicId = Guid.NewGuid(),
                    TopicName = "Linked Lists",
                    SolvedProblems = 10,
                    TotalProblems = 20,
                    ProgressPercentage = 50.0,
                    AverageDifficulty = "Easy",
                    Problems = new List<TopicProblemResponse>
                    {
                        new TopicProblemResponse { ProblemId = Guid.NewGuid(), ProblemName = "Reverse a Linked List", Difficulty = DifficultyLevel.Medium, ResolvedStatus = ResolvedStatus.Solved},
                        new TopicProblemResponse { ProblemId = Guid.NewGuid(), ProblemName = "Detect Cycle", Difficulty = DifficultyLevel.Easy, ResolvedStatus = ResolvedStatus.Attempted}
                    }
                }
            };

            _mockService.Setup(service => service.GetStudentTopicListAsync(classroomId, studentId))
                        .ReturnsAsync(mockTopics);

            var result = await _controller.GetTopicListByStudent(classroomId, studentId);

            Assert.IsNotNull(result);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());

            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
            Assert.IsNotNull(okResult.Value);

            var actionResponse = okResult.Value as ActionResponse<List<StudentTopicListResponse>>;
            Assert.IsNotNull(actionResponse);
            Assert.IsNotNull(actionResponse!.Result);

            var returnedData = actionResponse.Result;
            Assert.That(returnedData!.Count, Is.EqualTo(2));
            Assert.That(returnedData[0].TopicName, Is.EqualTo("Arrays and Strings"));
            Assert.That(returnedData[0].AverageDifficulty, Is.EqualTo("Medium"));
            Assert.That(returnedData[0].ProgressPercentage, Is.EqualTo(100.0));
        }

        [Test]
        public async Task GetStudentTopicProgress_NotFound_ReturnsBadRequest()
        {
            var studentId = Guid.NewGuid();
            var classroomId = Guid.NewGuid();

            _mockService.Setup(service => service.GetStudentTopicListAsync(classroomId, studentId))
                        .ThrowsAsync(new DomainException("Classroom not found"));

            var result = await _controller.GetTopicListByStudent(classroomId, studentId);

            Assert.IsNotNull(result);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());

            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.IsNotNull(badRequestResult.Value);
            Assert.That(badRequestResult.Value.ToString(), Does.Contain("Classroom not found"));
        }
    }
}
