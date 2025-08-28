using APIs.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Services;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Problem;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTest
{
    [TestFixture]
    public class ProblemControllerTests
    {
        private Mock<ICoreProvider> _mockProvider;
        private Mock<IProblemService> _mockService;
        private ProblemController _controller;

        [SetUp]
        public void Setup()
        {
            _mockProvider = new Mock<ICoreProvider>();
            _mockService = new Mock<IProblemService>();
            _controller = new ProblemController(_mockProvider.Object, _mockService.Object);
        }

        [Test]
        public async Task GetProblemById_ValidId_ReturnsOk()
        {
            var problemId = Guid.NewGuid();
            var problemResponse = new ProblemResponse { Id = problemId, Name = "Sample Problem" };

            _mockService.Setup(s => s.GetProblemByIdAsync(problemId)).ReturnsAsync(problemResponse);

            var result = await _controller.GetProblemById(problemId);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<ProblemResponse>>(okResult.Value);
            var response = okResult.Value as ActionResponse<ProblemResponse>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Id, Is.EqualTo(problemId));
        }

        [Test]
        public void GetProblemById_NotFound_ThrowsDomainException()
        {
            var problemId = Guid.NewGuid();

            _mockService.Setup(s => s.GetProblemByIdAsync(problemId)).ThrowsAsync(new DomainException("Problem not found"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.GetProblemById(problemId));
            Assert.That(ex.Message, Is.EqualTo("Problem not found"));
        }

        [Test]
        public async Task GetAllProblems_ValidRequest_ReturnsOk()
        {
            var request = new GetAllProblemRequest();
            var problemResponses = new List<ProblemResponse> { new ProblemResponse { Id = Guid.NewGuid(), Name = "Problem 1" } };
            var listResult = new ListResult<ProblemResponse>(problemResponses, 1);

            _mockService.Setup(s => s.GetAllProblemsAsync(request)).ReturnsAsync(listResult);

            var result = await _controller.GetAllProblems(request);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<ListResult<ProblemResponse>>>(okResult.Value);
            var response = okResult.Value as ActionResponse<ListResult<ProblemResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Items.ToList(), Has.Count.EqualTo(1));
        }

        [Test]
        public Task GetAllProblems_InvalidRequest_ThrowsDomainException()
        {
            var request = new GetAllProblemRequest();

            _mockService.Setup(s => s.GetAllProblemsAsync(request)).ThrowsAsync(new DomainException("Error fetching problems"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.GetAllProblems(request));

            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Is.EqualTo("Error fetching problems"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task CreateOrUpdateProblem_ValidRequest_ReturnsOk()
        {
            var problemRequest = new ProblemRequest { Name = "New Problem" };
            var problemId = Guid.NewGuid();

            _mockService
                .Setup(s => s.CreateOrUpdateProblemAsync(problemRequest))
                .ReturnsAsync(problemId);

            var result = await _controller.CreateOrUpdateProblem(problemRequest);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.Value, Is.InstanceOf<ActionResponse<Guid>>());

            var response = okResult.Value as ActionResponse<Guid>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo(problemId));
        }


        [Test]
        public void CreateOrUpdateProblem_InvalidRequest_ThrowsDomainException()
        {
            var problemRequest = new ProblemRequest { Name = "New Problem" };

            _mockService.Setup(s => s.CreateOrUpdateProblemAsync(problemRequest)).ThrowsAsync(new DomainException("Error creating problem"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.CreateOrUpdateProblem(problemRequest));
            Assert.That(ex.Message, Is.EqualTo("Error creating problem"));
        }

        [Test]
        public async Task DeActivateProblem_ValidId_ReturnsOk()
        {
            var problemId = Guid.NewGuid();

            _mockService.Setup(s => s.DeActiveProblemAsync(problemId)).ReturnsAsync(true);

            var result = await _controller.DeActive(problemId);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<string>>(okResult.Value);
            var response = okResult.Value as ActionResponse<string>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo("Action Success"));
        }

        [Test]
        public void DeactivateProblem_NotFound_ThrowsDomainException()
        {
            var problemId = Guid.NewGuid();

            _mockService.Setup(s => s.DeActiveProblemAsync(problemId)).ThrowsAsync(new DomainException("Problem not found"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.DeActive(problemId));
            Assert.That(ex.Message, Is.EqualTo("Problem not found"));
        }
    }
}
