using APIs.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Services;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace UnitTest
{
    [TestFixture]
    public class ProfileControllerTests
    {
        private Mock<ICoreProvider> _mockCoreProvider;
        private Mock<IUserService> _mockUserService;
        private ProfileController _controller;

        [SetUp]
        public void Setup()
        {
            _mockCoreProvider = new Mock<ICoreProvider>();
            _mockUserService = new Mock<IUserService>();
            _controller = new ProfileController(_mockCoreProvider.Object, _mockUserService.Object);
        }

        [Test]
        public async Task GetUserById_ValidId_ReturnsOk()
        {
            var userId = Guid.NewGuid();
            var userResponse = new UserResponse { Id = userId, Name = "A", UserName = "A", Code = "de170222", Email = "A@fpt.edu.vn" };

            _mockUserService.Setup(s => s.GetUserByIdAsync(userId)).ReturnsAsync(userResponse);

            var result = await _controller.GetUserById(userId);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<UserResponse>>(okResult.Value);
            var response = okResult.Value as ActionResponse<UserResponse>;
            Assert.IsNotNull(response);
            Assert.That(response.Result.Id, Is.EqualTo(userId));
        }

        [Test]
        public void GetUserById_StudentDoesNotExist_ThrowException()
        {
            var userId = Guid.NewGuid();
            _mockUserService.Setup(s => s.GetUserByIdAsync(userId)).ThrowsAsync(new DomainException("User not found"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.GetUserById(userId));
            Assert.That(ex.Message, Is.EqualTo("User not found"));
        }


        [Test]
        public async Task UpdateUserProfile_Authorized_ReturnsOk()
        {
            var userId = Guid.NewGuid();
            var mockAvatar = new Mock<IFormFile>();
            var updateUserRequest = new UpdateUserProfileRequest { Avatar = mockAvatar.Object, Bio = "bio" };

            var userClaims = new List<Claim> { new Claim("USER_ID", userId.ToString()) };
            var user = new ClaimsPrincipal(new ClaimsIdentity(userClaims));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            _mockUserService.Setup(s => s.UpdateUserProfileAsync(userId, updateUserRequest)).ReturnsAsync(new UserProfileResponse
            {
                AvatarFileName = "test_file.png",
                Bio = "bio"
            });

            var result = await _controller.UpdateUserProfile(userId, updateUserRequest);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse>(okResult.Value);
        }

        [Test]
        public async Task UpdateUserProfile_UserIdDoesNotMatch_ReturnsUnauthorized()
        {
            var userId = Guid.NewGuid();
            var mockAvatar = new Mock<IFormFile>();
            var updateUserRequest = new UpdateUserProfileRequest { Avatar = mockAvatar.Object, Bio = "bio" };

            var userClaims = new List<Claim> { new Claim("USER_ID", Guid.NewGuid().ToString()) };
            var user = new ClaimsPrincipal(new ClaimsIdentity(userClaims));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            var result = await _controller.UpdateUserProfile(userId, updateUserRequest);

            Assert.IsInstanceOf<BadRequestObjectResult>(result);
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.IsInstanceOf<FailActionResponse>(badRequestResult.Value);
            var response = badRequestResult.Value as FailActionResponse;
            Assert.IsNotNull(response);
            Assert.That(response.Message, Is.EqualTo("Unauthorized user."));
        }

        [Test]
        public Task UpdateUserProfile_DatabaseConnectionFailed_ThrowException()
        {
            var userId = Guid.NewGuid();
            var mockAvatar = new Mock<IFormFile>();
            var updateUserRequest = new UpdateUserProfileRequest { Avatar = mockAvatar.Object, Bio = "bio" };
            var userClaims = new List<Claim> { new Claim("USER_ID", userId.ToString()) };
            var user = new ClaimsPrincipal(new ClaimsIdentity(userClaims));
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            _mockUserService.Setup(s => s.UpdateUserProfileAsync(userId, updateUserRequest))
                .ThrowsAsync(new DomainException("Failed to update user profile"));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.UpdateUserProfile(userId, updateUserRequest));
            Assert.That(ex.Message, Is.EqualTo("Failed to update user profile"));
            return Task.CompletedTask;
        }
    }
}