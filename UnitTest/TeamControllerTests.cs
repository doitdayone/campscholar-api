using APis.Controllers.APis.Controllers;
using AutoMapper;
using CleanBase.Core.Domain;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Team;
using Core.ViewModels.Responses.Team;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;

namespace UnitTest
{
    [TestFixture]
    public class TeamControllerTests
    {
        private Mock<ITeamService> _mockService;
        private Mock<ICoreProvider> _mockCoreProvider;
        private Mock<IIdentityProvider> _mockIdentityProvider;
        private TeamController _controller;
        private Guid _currentUserId;
        [SetUp]
        public void Setup()
        {
            _mockService = new Mock<ITeamService>();
            _mockCoreProvider = new Mock<ICoreProvider>();
            _mockIdentityProvider = new Mock<IIdentityProvider>();
            _mockCoreProvider.Setup(p => p.Mapper).Returns(new Mock<IMapper>().Object);

            _currentUserId = Guid.NewGuid();

            var mockIdentityInfo = new IdentityInfo(new System.Security.Claims.ClaimsPrincipal())
            {
                UserId = _currentUserId
            };

            _mockIdentityProvider.Setup(ip => ip.Identity).Returns(mockIdentityInfo);
            _mockCoreProvider.Setup(cp => cp.IdentityProvider).Returns(_mockIdentityProvider.Object);

            _controller = new TeamController(_mockCoreProvider.Object, _mockService.Object);
        }

        [Test]
        public async Task GetTeamById_Success_ReturnsOk()
        {
            var teamId = new Guid();
            var teamEntity = new Team
            {
                Name = "Coding only"
            };
            _mockService.Setup(service => service.GetByIdAsync(teamId)).ReturnsAsync(teamEntity);
            var result = await _controller.GetById(teamId);
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsNotNull(okResult.Value);
            Assert.That(okResult!.StatusCode, Is.EqualTo((int)HttpStatusCode.OK));
        }

        [Test]
        public Task GetById_NotFound_ThrowsInvalidOperationException()
        {
            var teamId = Guid.NewGuid();
            _mockService
                .Setup(service => service.GetByIdAsync(teamId))
                .ThrowsAsync(new InvalidOperationException("team not found"));
            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _controller.GetById(teamId));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("team not found"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task GetAll_ReturnsTeams()
        {
            var request = new GetAllTeamRequest();
            var teamEntities = new List<Team>
             {
                 new Team { Id = Guid.NewGuid(), LeaderId = Guid.NewGuid() },
                 new Team { Id = Guid.NewGuid(), LeaderId = Guid.NewGuid() }
              };
            _mockService.Setup(s => s.ListAsync(request)).ReturnsAsync(new ListResult<Team>(teamEntities, teamEntities.Count));
            _mockCoreProvider.Setup(p => p.Mapper.Map<ListResult<TeamResponse>>(It.IsAny<ListResult<Team>>()))
                         .Returns(new ListResult<TeamResponse>(
                             teamEntities.Select(t => new TeamResponse { Id = t.Id, LeaderId = t.LeaderId }).ToList(),
                             teamEntities.Count));

            var result = await _controller.GetAll(request);

            var okResult = result as OkObjectResult;
            var response = okResult.Value as ActionResponse<ListResult<TeamResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Items.Count, Is.EqualTo(teamEntities.Count));
        }


        [Test]
        public async Task CreateOrUpdate_ValidRequest_ReturnsSuccess()
        {
            var request = new TeamRequest { ContestId = Guid.NewGuid() };
            _mockService.Setup(s => s.CreateOrUpdateTeamAsync(request)).ReturnsAsync(request.ContestId);

            var result = await _controller.CreateOrUpdate(request);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.Value, Is.InstanceOf<ActionResponse<Guid>>());
            var response = okResult.Value as ActionResponse<Guid>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo(request.ContestId));
        }

        [Test]
        public Task CreateOrUpdate_InvalidRequest_ThrowsDomainException()
        {
            var request = new TeamRequest { ContestId = Guid.Empty };
            _mockService.Setup(s => s.CreateOrUpdateTeamAsync(request))
                        .ThrowsAsync(new DomainException("Invalid team data"));
            var ex = Assert.ThrowsAsync<DomainException>(async () =>
                          await _controller.CreateOrUpdate(request));
            Assert.IsNotNull(ex);
            Assert.That(ex.Message, Does.Contain("Invalid team data"));
            return Task.CompletedTask;
        }

        [Test]
        public async Task DeActive_ValidId_ReturnsSuccess()
        {
            var teamId = Guid.NewGuid();
            _mockService.Setup(s => s.DeleteTeamAsync(teamId)).ReturnsAsync(true);

            var result = await _controller.Delete(teamId);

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
            var teamId = Guid.NewGuid();
            _mockService.Setup(s => s.DeleteTeamAsync(teamId)).ReturnsAsync(false);

            var result = await _controller.Delete(teamId);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var okResult = result as BadRequestObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.Value, Is.InstanceOf<FailActionResponse>());
            var response = okResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("Team could not be found or you are unable to delete this team"));
        }

        [Test]
        public async Task GetAvailableUsersToInvite_Success_ReturnsOk()
        {
            // Arrange
            var teamId = Guid.NewGuid();
            var searchKeyword = "John";
            var users = new List<UserPreviewInfoResponse>
            {
                new UserPreviewInfoResponse { Id = Guid.NewGuid(), Name = "John Doe", Email = "john.doe@example.com", Code = "JD123" },
                new UserPreviewInfoResponse { Id = Guid.NewGuid(), Name = "Jane Smith", Email = "jane.smith@example.com", Code = "JS456" }
            };

            _mockService.Setup(s => s.GetAvailableUsersToInvite(teamId, searchKeyword))
                .ReturnsAsync(users);

            // Act
            var result = await _controller.GetAvailableUsersToInvite(teamId, searchKeyword);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<List<UserPreviewInfoResponse>>>(okResult.Value);
            var response = okResult.Value as ActionResponse<List<UserPreviewInfoResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Count, Is.EqualTo(users.Count));
        }

        [Test]
        public async Task GetAvailableUsersToInvite_KeywordNotFound_ReturnsOk()
        {
            // Arrange
            var teamId = Guid.NewGuid();
            var searchKeyword = "abc";
            var users = new List<UserPreviewInfoResponse> { };

            _mockService.Setup(s => s.GetAvailableUsersToInvite(teamId, searchKeyword))
                .ReturnsAsync(users);

            // Act
            var result = await _controller.GetAvailableUsersToInvite(teamId, searchKeyword);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<List<UserPreviewInfoResponse>>>(okResult.Value);
            var response = okResult.Value as ActionResponse<List<UserPreviewInfoResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Count, Is.EqualTo(0));
        }

        [Test]
        public async Task GetTeamsForCurrentUser_Success_ReturnsOk()
        {
            // Arrange
            var teams = new List<TeamResponse>
            {
                new TeamResponse { Id = Guid.NewGuid(), Name = "Team A", LeaderId = _currentUserId },
                new TeamResponse { Id = Guid.NewGuid(), Name = "Team B", LeaderId = _currentUserId }
            };

            _mockService.Setup(s => s.GetTeamsByCurrentUserAsync(_currentUserId))
                .ReturnsAsync(teams);

            // Act
            var result = await _controller.GetTeamsForCurrentUser();

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<List<TeamResponse>>>(okResult.Value);
            var response = okResult.Value as ActionResponse<List<TeamResponse>>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Count, Is.EqualTo(teams.Count));
        }

        [Test]
        public async Task GetTeamsForCurrentUser_UserNotFound_ReturnsBadRequest()
        {
            // Arrange
            var mockIdentityInfo = new IdentityInfo(new System.Security.Claims.ClaimsPrincipal())
            {
                UserId = Guid.Empty
            };
            _mockIdentityProvider.Setup(ip => ip.Identity).Returns(mockIdentityInfo);
            _mockCoreProvider.Setup(cp => cp.IdentityProvider).Returns(_mockIdentityProvider.Object);
            var result = await _controller.GetTeamsForCurrentUser();

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());
            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("User not found."));
        }

        [Test]
        public async Task GetTeamForContest_Success_ReturnsOk()
        {
            // Arrange
            var contestId = Guid.NewGuid();
            var team = new TeamResponse { Id = Guid.NewGuid(), Name = "Contest Team", LeaderId = _currentUserId };

            _mockService.Setup(s => s.GetTeamForContestAsync(_currentUserId, contestId))
                .ReturnsAsync(team);

            // Act
            var result = await _controller.GetTeamForContest(contestId);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<TeamResponse>>(okResult.Value);
            var response = okResult.Value as ActionResponse<TeamResponse>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Id, Is.EqualTo(team.Id));
        }

        [Test]
        public async Task GetTeamForContest_UserNotFound_ReturnsBadRequest()
        {
            // Arrange
            var mockIdentityInfo = new IdentityInfo(new System.Security.Claims.ClaimsPrincipal())
            {
                UserId = Guid.Empty
            };
            _mockIdentityProvider.Setup(ip => ip.Identity).Returns(mockIdentityInfo);
            _mockCoreProvider.Setup(cp => cp.IdentityProvider).Returns(_mockIdentityProvider.Object);
            var contestId = Guid.NewGuid();

            // Act
            var result = await _controller.GetTeamForContest(contestId);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());
            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("User not found."));
        }

        [Test]
        public async Task RegisterContest_Success_ReturnsOk()
        {
            // Arrange
            var request = new RegisterContestRequest
            {
                TeamId = Guid.NewGuid(),
                ContestId = Guid.NewGuid(),
                IsInvidual = false
            };

            _mockService.Setup(s => s.RegisterContestAsync(request))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.RegisterContest(request);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<bool>>(okResult.Value);
            var response = okResult.Value as ActionResponse<bool>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.True);
        }
    }
}
