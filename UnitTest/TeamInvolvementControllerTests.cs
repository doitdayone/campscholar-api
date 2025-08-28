using APIs.Controllers;
using AutoMapper;
using CleanBase.Core.Domain;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Interfaces;
using Core.Services;
using Core.ViewModels.Requests.TeamInvolvement;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.TeamInvolvement;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTest
{
    [TestFixture]
    public class TeamInvolvementControllerTests
    {
        private Mock<ICoreProvider> _mockCoreProvider;
        private Mock<IIdentityProvider> _mockIdentityProvider;
        private Mock<ITeamInvolvementService> _mockService;
        private Mock<IIdentityService> _mockIdentityService;
        private TeamInvolvementController _controller;
        private Guid _currentUserId;

        [SetUp]
        public void Setup()
        {
            _mockCoreProvider = new Mock<ICoreProvider>();
            _mockIdentityProvider = new Mock<IIdentityProvider>();
            _mockService = new Mock<ITeamInvolvementService>();
            _mockIdentityService = new Mock<IIdentityService>(); // ✅ Thêm mock cho IIdentityService

            _currentUserId = Guid.NewGuid();

            var mockIdentityInfo = new IdentityInfo(new System.Security.Claims.ClaimsPrincipal())
            {
                UserId = _currentUserId
            };

            _mockIdentityProvider.Setup(ip => ip.Identity).Returns(mockIdentityInfo);
            _mockCoreProvider.Setup(cp => cp.IdentityProvider).Returns(_mockIdentityProvider.Object);

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(m => m.Map<TeamInvolvementResponse>(It.IsAny<TeamInvolvement>()))
                      .Returns<TeamInvolvement>(t => new TeamInvolvementResponse
                      {
                          TeamId = t.TeamId,
                          MemberId = t.MemberId
                      });

            _mockCoreProvider.Setup(p => p.Mapper).Returns(mockMapper.Object);

            _controller = new TeamInvolvementController(_mockCoreProvider.Object, _mockService.Object, _mockIdentityService.Object);
        }

        [Test]
        public async Task Invite_LeaderAuthorized_ReturnsOk()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberCode = "USER123" };
            var mockUser = new User { Id = Guid.NewGuid(), Code = "USER123", Name = "Test User", InitialPassword ="aaaaaa" }; 

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(true);
            _mockIdentityService.Setup(s => s.FindUserAsync(It.IsAny<FindUserRequest>()))
                                .ReturnsAsync(mockUser); 
            _mockService.Setup(s => s.CheckNoDuplicateMemberIdAsync(request.TeamId, mockUser.Id)).ReturnsAsync(true);
            _mockService.Setup(s => s.SaveAsync(It.IsAny<TeamInvolvementRequest>()))
                        .ReturnsAsync(new TeamInvolvement { TeamId = request.TeamId, MemberId = mockUser.Id });

            var result = await _controller.Invite(request);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task Invite_NotLeader_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(false);

            var result = await _controller.Invite(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("You are not authorized to perform this action."));
        }


        [Test]
        public async Task Invite_DuplicateMember_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberCode = "USER123" };
            var mockUser = new User { Id = Guid.NewGuid(), Code = "USER123", Name = "Test User", InitialPassword = "aaaaaa" };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(true);
            _mockIdentityService.Setup(s => s.FindUserAsync(It.IsAny<FindUserRequest>()))
                                .ReturnsAsync(mockUser); 
            _mockService.Setup(s => s.CheckNoDuplicateMemberIdAsync(request.TeamId, mockUser.Id))
                        .ThrowsAsync(new DomainException("This member is already part of the team."));

            var result = await _controller.Invite(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("This member is already part of the team."));
        }

        [Test]
        public async Task AcceptInvitation_ValidRequest_ReturnsOk()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.AcceptAsync(request)).Returns(Task.CompletedTask);

            var result = await _controller.AcceptInvitation(request);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void AcceptInvitation_InvalidRequest_ThrowsDomainException()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            _mockService.Setup(s => s.AcceptAsync(request)).ThrowsAsync(new DomainException("Invalid Invitation"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.AcceptInvitation(request));
            Assert.That(ex.Message, Is.EqualTo("Invalid Invitation"));
        }

        [Test]
        public async Task DeclineInvitation_ValidRequest_ReturnsOk()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.DeclineAsync(request)).Returns(Task.CompletedTask);

            var result = await _controller.DeclineInvitation(request);

            Assert.IsInstanceOf<OkObjectResult>(result);
        }

        [Test]
        public void DeclineInvitation_ThrowsDomainException()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.DeclineAsync(request))
                        .ThrowsAsync(new DomainException("Some error occurred"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.DeclineInvitation(request));

            Assert.That(ex.Message, Is.EqualTo("Some error occurred"));
        }

        [Test]
        public async Task KickMember_Leader_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(false);

            var result = await _controller.KickMember(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("You are not authorized to perform this action."));
        }


        [Test]
        public async Task KickMember_ValidRequest_ReturnsOk()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(true);
            _mockService.Setup(s => s.DeleteTeamInvolvementAsync(request)).ReturnsAsync(true);

            var result = await _controller.KickMember(request);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.That(okResult.Value, Is.InstanceOf<ActionResponse<string>>());

            var response = okResult.Value as ActionResponse<string>;
            Assert.IsNotNull(response);
            Assert.That(response.Result, Is.EqualTo("Kick Success"));
        }

        [Test]
        public async Task KickMember_DeleteFailed_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(true);
            _mockService.Setup(s => s.DeleteTeamInvolvementAsync(request)).ReturnsAsync(false);

            var result = await _controller.KickMember(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("Kick Failed"));
        }

        [Test]
        public void LeaveTeam_NotAuthorized_ThrowsDomainException()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = Guid.NewGuid() };

            var result = _controller.LeaveTeam(request);

            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task LeaveTeam_ValidRequest_ReturnsOk()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(false);
            _mockService.Setup(s => s.DeleteTeamInvolvementAsync(request)).ReturnsAsync(true);

            var result = await _controller.LeaveTeam(request);

            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public async Task LeaveTeam_Leader_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(true);

            var result = await _controller.LeaveTeam(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("You are leader who weren't allowed to leave"));
        }

        [Test]
        public async Task LeaveTeam_DeleteFailed_ReturnsBadRequest()
        {
            var request = new TeamInvolvementRequest { TeamId = Guid.NewGuid(), MemberId = _currentUserId };

            _mockService.Setup(s => s.CheckIsLeaderAsync(request.TeamId)).ReturnsAsync(false);
            _mockService.Setup(s => s.DeleteTeamInvolvementAsync(request)).ReturnsAsync(false);

            var result = await _controller.LeaveTeam(request);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.That(badRequestResult.Value, Is.InstanceOf<FailActionResponse>());

            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("Leave Failed"));
        }
    }
}
