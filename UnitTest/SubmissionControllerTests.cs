using APis.Controllers.APis.Controllers;
using CleanBase.Core.Domain;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Submission;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;
using System.Security.Claims;

namespace UnitTest
{
    [TestFixture]
    public class SubmissionControllerTests
    {
        private Mock<ISubmissionService> _mockService;
        private Mock<IUserService> _mockUserService;
        private Mock<ISubmissionHistoryService> _mockSubmissionHistoryService;
        private Mock<ICoreProvider> _mockProvider;
        private SubmissionController _controller;

        private Guid _userId = Guid.NewGuid();

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<ISubmissionService>();
            _mockUserService = new Mock<IUserService>();
            _mockUserService = new Mock<IUserService>();
            _mockSubmissionHistoryService = new Mock<ISubmissionHistoryService>();

            // setup mock provider
            var claims = new List<Claim>
                {
                    new Claim("USER_ID", _userId.ToString())
                };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);
            var identityInfo = new IdentityInfo(claimsPrincipal);
            _mockProvider = new Mock<ICoreProvider>();
            _controller = new SubmissionController(_mockProvider.Object, _mockService.Object, _mockSubmissionHistoryService.Object, _mockUserService.Object);
            _mockProvider.Setup(m => m.IdentityProvider.Identity).Returns(identityInfo);

            _controller = new SubmissionController(_mockProvider.Object, _mockService.Object, _mockSubmissionHistoryService.Object, _mockUserService.Object);
        }

        [Test]
        public async Task RunPreview_Success_ReturnsOk()
        {
            var request = new RunSubmissionRequest
            {
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "",
                Language = Language.Python
            };

            var response = new ExecuteSubmissionResponse
            {
                ExecuteResultList = [
                        new ExecuteResultResponse {
                            TestCaseId = "1",
                            IsPassed = true,
                            UserOutput = "",
                            ExecutionTime = 0,
                            MemoryUsageInMB = 0,
                        }
                    ]
            };

            _mockService.Setup(service => service.RunPublicTestCasesSubmissionAsync(request)).ReturnsAsync(response);

            var result = await _controller.RunPreview(request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult.Value);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public async Task RunPreview_WithErrorInExecution_ReturnsExecuteResultWithError()
        {
            var request = new RunSubmissionRequest
            {
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "",
                Language = Language.Python
            };

            var executeResponse = new ExecuteSubmissionResponse
            {
                Error = new SubmissionError
                {
                    Status = SubmissionErrorStatus.Timeout
                }
            };

            _mockService.Setup(service => service.RunPublicTestCasesSubmissionAsync(request)).ReturnsAsync(executeResponse);

            var result = await _controller.RunPreview(request);

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<ExecuteSubmissionResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<ExecuteSubmissionResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(executeResponse));
        }

        [Test]
        public void Submit_UnAuthorized_ThrowException()
        {
            var submissionRequest = new SubmissionRequest
            {
                UserId = _userId,
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "sample code",
                Language = Language.CSharp
            };

            var executeResponse = new ExecuteSubmissionResponse
            {
                ExecuteResultList = [
                        new ExecuteResultResponse {
                            TestCaseId = "1",
                            IsPassed = true,
                            UserOutput = "",
                            ExecutionTime = 0,
                            MemoryUsageInMB = 0,
                        }
                    ]
            };

            _mockService
                .Setup(s => s.RunAllTestCasesSubmissionAsync(
                    It.Is<RunSubmissionRequest>(r =>
                        r.ProblemId == submissionRequest.ProblemId &&
                        r.SubmissionCode == submissionRequest.SubmissionCode &&
                        r.Language == submissionRequest.Language)))
                .ReturnsAsync(executeResponse);

            _mockService.Setup(s => s.CreateOrUpdateSubmissionAsync(submissionRequest))
                    .ThrowsAsync(new DomainException("Don't have authorization", ErrorCode.UnAuthorized));

            // Assert
            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.Submit(submissionRequest));

            Assert.That(ex.Message, Is.EqualTo($"Don't have authorization"));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.UnAuthorized));
        }

        [Test]
        public async Task Submit_WithErrorInExecution_ReturnsExecuteResult()
        {
            var submissionRequest = new SubmissionRequest
            {
                UserId = _userId,
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "sample code",
                Language = Language.CSharp
            };

            var executeResponse = new ExecuteSubmissionResponse
            {
                Error = new SubmissionError
                {
                    Status = SubmissionErrorStatus.Timeout
                }
            };

            _mockService
                .Setup(s => s.RunAllTestCasesSubmissionAsync(
                    It.Is<RunSubmissionRequest>(r =>
                        r.ProblemId == submissionRequest.ProblemId &&
                        r.SubmissionCode == submissionRequest.SubmissionCode &&
                        r.Language == submissionRequest.Language)))
                .ReturnsAsync(executeResponse);

            var result = await _controller.Submit(submissionRequest);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult.Value);
            Assert.IsInstanceOf<ActionResponse<ExecuteSubmissionResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<ExecuteSubmissionResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(executeResponse));

            // No grading or history creation should occur
            _mockService.Verify(s => s.CreateOrUpdateSubmissionAsync(It.IsAny<SubmissionRequest>()), Times.Never);
            _mockSubmissionHistoryService.Verify(s => s.CreateSubmissionHistoryAsync(It.IsAny<CreateSubmissionHistoryRequest>()), Times.Never);
        }

        [Test]
        public async Task Submit_Success_ReturnsOk()
        {
            var userId = _userId;
            var problemId = Guid.NewGuid();

            var submissionRequest = new SubmissionRequest
            {
                UserId = userId,
                ProblemId = problemId,
                SubmissionCode = "sample code",
                Language = Language.CSharp,
            };

            var submissionResponse = new SubmissionResponse
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProblemId = problemId,
                SubmissionCode = "sample code",
                Language = Language.CSharp,
                SubmissionCount = 1,
                UpdatedDate = DateTime.Now
            };

            _mockService
                .Setup(s => s.CreateOrUpdateSubmissionAsync(submissionRequest))
                .ReturnsAsync(submissionResponse);

            var executeResponse = new ExecuteSubmissionResponse
            {
                ExecuteResultList = [
                        new ExecuteResultResponse {
                            TestCaseId = "1",
                            IsPassed = true,
                            UserOutput = "",
                            ExecutionTime = 0,
                            MemoryUsageInMB = 0,
                        }
                    ]
            };

            _mockService
                .Setup(s => s.RunAllTestCasesSubmissionAsync(
                    It.Is<RunSubmissionRequest>(r =>
                        r.ProblemId == submissionRequest.ProblemId &&
                        r.SubmissionCode == submissionRequest.SubmissionCode &&
                        r.Language == submissionRequest.Language)))
                .ReturnsAsync(executeResponse);

            var gradingResponse = new GradingAfterExecuteResponse
            {
                Runtime = 1.23,
                TotalPassedTestCases = 5,
                TotalTestCases = 5,
                TotalMemoryUsageInMB = 128,
                Score = 100
            };

            _mockService
                .Setup(s => s.GradeSubmissionAsync(executeResponse, submissionResponse.Id, submissionResponse.SubmissionCount))
                .ReturnsAsync(gradingResponse);

            _mockSubmissionHistoryService
                .Setup(s => s.CreateSubmissionHistoryAsync(It.IsAny<CreateSubmissionHistoryRequest>()))
                .Returns(Task.CompletedTask);
            _mockSubmissionHistoryService
                .Setup(s => s.RemoveLastIfExeedMaxHistoryNumberAsync(submissionResponse.UserId, submissionResponse.ProblemId))
                .Returns(Task.CompletedTask);

            var result = await _controller.Submit(submissionRequest);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<GradingAfterExecuteResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<GradingAfterExecuteResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(gradingResponse));

            // Verify that a history creation request was created with the correct data
            _mockSubmissionHistoryService.Verify(s => s.CreateSubmissionHistoryAsync(
                It.Is<CreateSubmissionHistoryRequest>(req =>
                    req.UserId == submissionResponse.UserId &&
                    req.ProblemId == submissionResponse.ProblemId &&
                    req.SubmissionCode == submissionResponse.SubmissionCode &&
                    req.Language == submissionResponse.Language &&
                    req.Runtime == gradingResponse.Runtime &&
                    req.TotalPassedTestCases == gradingResponse.TotalPassedTestCases &&
                    req.TotalTestCases == gradingResponse.TotalTestCases &&
                    req.TotalMemoryUsageInMB == gradingResponse.TotalMemoryUsageInMB &&
                    req.Score == gradingResponse.Score)),
                Times.Once);

            _mockSubmissionHistoryService.Verify(s => s.RemoveLastIfExeedMaxHistoryNumberAsync(submissionResponse.UserId, submissionResponse.ProblemId), Times.Once);
        }

        [Test]
        public async Task GetCurrentSubmission_Success_ReturnsOk()
        {
            var userId = Guid.NewGuid();
            var problemId = Guid.NewGuid();
            var submissionResponse = new SubmissionResponse
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProblemId = userId,
                SubmissionCode = "sample code",
                Language = Language.CSharp,
                SubmissionCount = 1,
                UpdatedDate = DateTime.Now
            };

            _mockService
                .Setup(s => s.GetCurrentSubmissionAsync(userId, problemId))
                .ReturnsAsync(submissionResponse);

            var result = await _controller.GetCurrentSubmission(userId, problemId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<SubmissionResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<SubmissionResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(submissionResponse));
        }

        [Test]
        public async Task GetAllHistories_Success_ReturnsOk()
        {
            var userId = Guid.NewGuid();
            var problemId = Guid.NewGuid();
            var histories = new List<SubmissionHistoryResponse>
            {
                new SubmissionHistoryResponse
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ProblemId = problemId,
                    SubmissionCode = "sample code",
                    Language = Language.CSharp,
                    TotalPassedTestCases = 4,
                    TotalTestCases = 4,
                    Runtime = 1.2,
                    UpdatedDate = DateTime.Now,
                    Score = 8,
                    TotalMemoryUsageInMB = 0.5
                },
                new SubmissionHistoryResponse
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ProblemId = problemId,
                    SubmissionCode = "sample code",
                    Language = Language.Python,
                    TotalPassedTestCases = 3,
                    TotalTestCases = 4,
                    Runtime = 0.8,
                    UpdatedDate = DateTime.Now,
                    Score = 6.5,
                    TotalMemoryUsageInMB = 0.5
                }
            };

            _mockSubmissionHistoryService
                .Setup(s => s.GetSubmissionHistoriesAsync(userId, problemId))
                .ReturnsAsync(histories);

            var result = await _controller.GetAllHistories(userId, problemId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<List<SubmissionHistoryResponse>>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<List<SubmissionHistoryResponse>>;
            Assert.That(actionResponse!.Result, Is.EqualTo(histories));
        }

        [Test]
        public async Task GetHistoryById_Success_ReturnsOk()
        {
            var historyId = Guid.NewGuid();
            var historyResponse = new SubmissionHistoryResponse
            {
                Id = historyId,
                UserId = Guid.NewGuid(),
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "sample code",
                Language = Language.Python,
                TotalPassedTestCases = 3,
                TotalTestCases = 4,
                Runtime = 0.8,
                UpdatedDate = DateTime.Now,
                Score = 6.5,
                TotalMemoryUsageInMB = 0.5
            };

            _mockSubmissionHistoryService
                .Setup(s => s.GetSubmissionHistoryByIdAsync(historyId))
                .ReturnsAsync(historyResponse);

            var result = await _controller.GetHistoryById(historyId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<SubmissionHistoryResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<SubmissionHistoryResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(historyResponse));
        }

        [Test]
        public async Task SubmitSQL_Success_ReturnsOk()
        {
            // Arrange
            var submissionRequest = new SubmissionRequest
            {
                UserId = _userId,
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "SELECT * FROM Users",
                Language = Language.MSSQL
            };

            var submissionResponse = new SubmissionResponse
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                ProblemId = submissionRequest.ProblemId,
                SubmissionCode = submissionRequest.SubmissionCode,
                Language = submissionRequest.Language,
                SubmissionCount = 1,
                UpdatedDate = DateTime.Now
            };

            _mockService.Setup(s => s.CreateOrUpdateSubmissionAsync(submissionRequest))
                .ReturnsAsync(submissionResponse);

            var executeResponse = new ExecuteSQLSubmissionResponse
            {
                Success = true,
                Correct = true,
            };

            _mockService.Setup(s => s.RunSQLSubmissionAsync(
                It.Is<RunSQLSubmissionRequest>(r =>
                    r.ProblemId == submissionResponse.ProblemId &&
                    r.Query == submissionResponse.SubmissionCode)))
                .ReturnsAsync(executeResponse);

            var gradingResponse = new GradingSQLAfterExecuteResponse
            {
                Id = Guid.NewGuid(),
                SubmissionId = submissionResponse.Id,
                Runtime = 0.5,
                Correct = true,
                TotalMemoryUsageInMB = 2.5,
                Score = 100
            };

            _mockService.Setup(s => s.GradeSQLSubmissionAsync(executeResponse, submissionResponse.Id, submissionResponse.SubmissionCount))
                .ReturnsAsync(gradingResponse);

            _mockSubmissionHistoryService.Setup(s => s.CreateSubmissionHistoryAsync(It.IsAny<CreateSubmissionHistoryRequest>()))
                .Returns(Task.CompletedTask);
            _mockSubmissionHistoryService.Setup(s => s.RemoveLastIfExeedMaxHistoryNumberAsync(submissionResponse.UserId, submissionResponse.ProblemId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.SubmitSQL(submissionRequest);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<GradingSQLAfterExecuteResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<GradingSQLAfterExecuteResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(gradingResponse));

            // Verify history creation with correct data
            _mockSubmissionHistoryService.Verify(s => s.CreateSubmissionHistoryAsync(
                It.Is<CreateSubmissionHistoryRequest>(req =>
                    req.UserId == submissionResponse.UserId &&
                    req.ProblemId == submissionResponse.ProblemId &&
                    req.SubmissionCode == submissionResponse.SubmissionCode &&
                    req.Language == Language.MSSQL &&
                    req.Runtime == gradingResponse.Runtime &&
                    req.TotalPassedTestCases == 1 &&
                    req.TotalTestCases == 1 &&
                    req.TotalMemoryUsageInMB == gradingResponse.TotalMemoryUsageInMB &&
                    req.Score == gradingResponse.Score)),
                Times.Once);
        }

        [Test]
        public async Task SubmitSQL_WithError_ReturnsExecuteResult()
        {
            // Arrange
            var submissionRequest = new SubmissionRequest
            {
                UserId = _userId,
                ProblemId = Guid.NewGuid(),
                SubmissionCode = "SELECT * FROM NonExistentTable",
                Language = Language.MSSQL
            };

            var submissionResponse = new SubmissionResponse
            {
                Id = Guid.NewGuid(),
                UserId = _userId,
                ProblemId = submissionRequest.ProblemId,
                SubmissionCode = submissionRequest.SubmissionCode,
                Language = submissionRequest.Language,
                SubmissionCount = 1,
                UpdatedDate = DateTime.Now
            };

            _mockService.Setup(s => s.CreateOrUpdateSubmissionAsync(submissionRequest))
                .ReturnsAsync(submissionResponse);

            var executeResponse = new ExecuteSQLSubmissionResponse
            {
                Success = false,
                Correct = false,
                Error = "Table 'NonExistentTable' doesn't exist",
            };

            _mockService.Setup(s => s.RunSQLSubmissionAsync(
                It.IsAny<RunSQLSubmissionRequest>()))
                .ReturnsAsync(executeResponse);

            // Act
            var result = await _controller.SubmitSQL(submissionRequest);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<ExecuteSQLSubmissionResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<ExecuteSQLSubmissionResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(executeResponse));

            // No grading or history creation should occur
            _mockSubmissionHistoryService.Verify(s => s.CreateSubmissionHistoryAsync(It.IsAny<CreateSubmissionHistoryRequest>()), Times.Never);
        }

        [Test]
        public async Task GetStudentSubmission_Success_ReturnsOk()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var problemId = Guid.NewGuid();
            var submissionDetail = new StudentSubmissionDetailResponse
            {
                SubmissionId = Guid.NewGuid(),
                SubmissionCode = "public static void Main() { Console.WriteLine(\"Hello World\"); }",
                SubmissionCount = 3,
                ProblemName = "Sample Problem"
            };

            _mockService.Setup(s => s.GetStudentSubmissionAsync(userId, problemId))
                .ReturnsAsync(submissionDetail);

            // Act
            var result = await _controller.GetStudentSubmission(userId, problemId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<StudentSubmissionDetailResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<StudentSubmissionDetailResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(submissionDetail));
        }

        [Test]
        public async Task GetScoreAndFeedback_Success_ReturnsOk()
        {
            // Arrange
            var submissionId = Guid.NewGuid();
            var scoreFeedback = new ScoreFeedbackResponse
            {
                SubmissionId = submissionId,
                Score = 85.0,
                Feedback = "Good attempt but could be optimized further."
            };

            _mockService.Setup(s => s.GetScoreAndFeedbackAsync(submissionId))
                .ReturnsAsync(scoreFeedback);

            // Act
            var result = await _controller.GetScoreAndFeedback(submissionId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<ScoreFeedbackResponse>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<ScoreFeedbackResponse>;
            Assert.That(actionResponse!.Result, Is.EqualTo(scoreFeedback));
        }

        [Test]
        public async Task UpdateScore_Success_ReturnsOk()
        {
            // Arrange
            var submissionId = Guid.NewGuid();
            var request = new UpdateScoreRequest { Score = 90.5 };

            _mockService.Setup(s => s.UpdateScoreAsync(submissionId, request.Score))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateScore(submissionId, request);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<bool>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<bool>;
            Assert.That(actionResponse!.Result, Is.EqualTo(true));

            // Verify service was called with correct parameters
            _mockService.Verify(s => s.UpdateScoreAsync(submissionId, request.Score), Times.Once);
        }

        [Test]
        public async Task UpdateFeedback_Success_ReturnsOk()
        {
            // Arrange
            var submissionId = Guid.NewGuid();
            var request = new UpdateFeedbackRequest { Feedback = "Great work! Consider using a more efficient algorithm." };

            _mockService.Setup(s => s.UpdateFeedbackAsync(submissionId, request.Feedback))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.UpdateFeedback(submissionId, request);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<bool>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<bool>;
            Assert.That(actionResponse!.Result, Is.EqualTo(true));

            // Verify service was called with correct parameters
            _mockService.Verify(s => s.UpdateFeedbackAsync(submissionId, request.Feedback), Times.Once);
        }

        [Test]
        public async Task GetTotalSubmissionHistories_Success_ReturnsOk()
        {
            // Arrange
            int expectedTotal = 1245;

            _mockSubmissionHistoryService.Setup(s => s.GetTotalSubmissionHistoryAsync())
                .ReturnsAsync(expectedTotal);

            // Act
            var result = await _controller.GetTotalSubmissionHistories();

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<int>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<int>;
            Assert.That(actionResponse!.Result, Is.EqualTo(expectedTotal));
        }

        [Test]
        public async Task GetUserActivity_ValidDateRange_ReturnsOk()
        {
            // Arrange
            var from = new DateTime(2023, 1, 1);
            var to = new DateTime(2023, 1, 31);

            var userActivity = new List<DailyCount>
            {
                new DailyCount { Date = new DateTime(2023, 1, 1), Count = 12 },
                new DailyCount { Date = new DateTime(2023, 1, 2), Count = 15 }
            };

            var submissions = new List<DailyCount>
            {
                new DailyCount { Date = new DateTime(2023, 1, 1), Count = 45 },
                new DailyCount { Date = new DateTime(2023, 1, 2), Count = 52 }
            };

            _mockUserService.Setup(s => s.GetDailyActiveUsersAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)))
                .ReturnsAsync(userActivity);

            _mockSubmissionHistoryService.Setup(s => s.GetDailySubmissionsAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)))
                .ReturnsAsync(submissions);

            // Act
            var result = await _controller.GetUserActivity(from, to);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);

            // Verify both services were called
            _mockUserService.Verify(s => s.GetDailyActiveUsersAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)), Times.Once);

            _mockSubmissionHistoryService.Verify(s => s.GetDailySubmissionsAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)), Times.Once);
        }

        [Test]
        public async Task GetUserActivity_InvalidDateRange_ReturnsBadRequest()
        {
            // Arrange
            var from = new DateTime(2023, 2, 1);
            var to = new DateTime(2023, 1, 31); // from is after to

            // Act
            var result = await _controller.GetUserActivity(from, to);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));

            // Verify no service calls were made
            _mockUserService.Verify(s => s.GetDailyActiveUsersAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
            _mockSubmissionHistoryService.Verify(s => s.GetDailySubmissionsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task GetLanguageInsights_ValidDateRange_ReturnsOk()
        {
            // Arrange
            var from = new DateTime(2023, 1, 1);
            var to = new DateTime(2023, 1, 31);

            var languageStats = new List<StatisticResponse>
            {
                new StatisticResponse { Name = "Python", Value = 425 },
                new StatisticResponse { Name = "JavaScript", Value = 312 },
                new StatisticResponse { Name = "CSharp", Value = 287 }
            };

            _mockSubmissionHistoryService.Setup(s => s.GetLanguageInsightsAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)))
                .ReturnsAsync(languageStats);

            // Act
            var result = await _controller.GetLanguageInsights(from, to);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult!.Value);
            Assert.IsInstanceOf<ActionResponse<List<StatisticResponse>>>(okResult.Value);
            var actionResponse = okResult.Value as ActionResponse<List<StatisticResponse>>;
            Assert.That(actionResponse!.Result, Is.EqualTo(languageStats));

            // Verify service was called with correct parameters
            _mockSubmissionHistoryService.Verify(s => s.GetLanguageInsightsAsync(
                It.Is<DateTime>(d => d.Date == from.Date),
                It.Is<DateTime>(d => d.Date == to.Date)), Times.Once);
        }

        [Test]
        public async Task GetLanguageInsights_InvalidDateRange_ReturnsBadRequest()
        {
            // Arrange
            var from = new DateTime(2023, 2, 1);
            var to = new DateTime(2023, 1, 31); // from is after to

            // Act
            var result = await _controller.GetLanguageInsights(from, to);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));

            // Verify no service calls were made
            _mockSubmissionHistoryService.Verify(s => s.GetLanguageInsightsAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
        }
    }
}
