using APis.Controllers.APis.Controllers;
using AutoMapper;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Contest;
using Core.ViewModels.Responses.Contest;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace UnitTest
{
    [TestFixture]
    public class ContestControllerTests
    {
        private Mock<IContestService> _mockService;
        private Mock<IProblemService> _mockProblemService;
        private Mock<ICoreProvider> _mockProvider;
        private ContestController _controller;

        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<IContestService>();
            _mockProblemService = new Mock<IProblemService>();
            _mockProvider = new Mock<ICoreProvider>();
            _mockProvider.Setup(p => p.Mapper).Returns(new Mock<IMapper>().Object);
            _controller = new ContestController(_mockProvider.Object, _mockService.Object, _mockProblemService.Object);
        }

        [Test]
        public async Task CreateOrUpdateContest_Success_ReturnsOk()
        {
            var contestId = Guid.NewGuid();
            var contestRequest = new ContestRequest
            {
                Id = contestId,
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddDays(1),
                TeamSize = 5,
                RegistrationDeadline = DateTime.UtcNow.AddHours(1)
            };
            _mockService.Setup(service => service.CreateOrUpdateAsync(contestRequest)).ReturnsAsync(contestId);
            var result = await _controller.CreateOrUpdate(contestRequest);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task CreateOrUpdateContest_InvalidContestStatus_ThrowsDomainException()
        {
            var contestRequest = new ContestRequest
            {
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddDays(1),
                TeamSize = 5,
                RegistrationDeadline = DateTime.UtcNow.AddHours(1)
            };
            _mockService
                .Setup(service => service.CreateOrUpdateAsync(contestRequest))
                .ThrowsAsync(new DomainException("Invalid data"));
            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                await _controller.CreateOrUpdate(contestRequest));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Invalid data"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task GetContestById_Success_ReturnsOk()
        {
            var contestId = new Guid("89448fa0-b568-4d25-8162-ddba5a39b371");
            var contestEntity = new ContestRespone
            {
                Name = "Coding only",
                Status = ContestStatus.ComingSoon.ToString()
            };
            _mockService.Setup(service => service.GetContestByIdAsync(contestId)).ReturnsAsync(contestEntity);
            var result = await _controller.GetById(contestId);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult.Value);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }


        [Test]
        public Task GetContestById_NotFound_ThrowsInvalidOperationException()
        {
            var contestId = Guid.NewGuid();
            _mockService
                .Setup(service => service.GetContestByIdAsync(contestId))
                .ThrowsAsync(new InvalidOperationException("Contest not found"));
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.GetById(contestId));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Contest not found"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task GetAllContests_Success_ReturnsOk()
        {
            var request = new GetAllContestRequest();
            var contestEntities = new List<ContestRespone>
            {
                new ContestRespone
                {
                    Name = "Test Contest",
                    StartTime = DateTime.UtcNow,
                    EndTime = DateTime.UtcNow.AddDays(1),
                    Status = ContestStatus.InProgress.ToString(),
                    ContestAuthorId = Guid.NewGuid(),
                    TeamSize = 5,
                    RegistrationDeadline = DateTime.UtcNow.AddHours(1)
                }
            };
            _mockService.Setup(service => service.GetAllContestsAsync(request)).ReturnsAsync(new ListResult<ContestRespone>(contestEntities));
            var result = await _controller.GetAll(request);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult.Value);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task GetAllContests_InvalidPaginationParameter_ReturnsBadRequest()
        {
            var request = new GetAllContestRequest { PageSize = -1, PageIndex = 1 };
            _mockService
                .Setup(service => service.GetAllContestsAsync(request))
                .ThrowsAsync(new InvalidOperationException("Invalid pagination parameters"));
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.GetAll(request));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Invalid pagination parameters"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task DeActiveContest_Success_ReturnsOk()
        {
            var contestId = Guid.NewGuid();
            _mockService.Setup(service => service.DeActiveContestAsync(contestId)).ReturnsAsync(true);
            var result = await _controller.DeActive(contestId);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public async Task DeActiveContest_InvalidContestId_ReturnsBadRequest()
        {
            var contestId = Guid.NewGuid();
            _mockService.Setup(service => service.DeActiveContestAsync(contestId)).ReturnsAsync(false);
            var result = await _controller.DeActive(contestId);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
        }
    }
}