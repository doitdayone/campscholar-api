using APIs.Controllers;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Constants;
using Core.Enums;
using Core.Identity.Interfaces;
using Core.Services;
using Core.ViewModels.Requests.Identity;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTest
{
    [TestFixture]
    public class IdentityControllerTests
    {
        private Mock<ICoreProvider> _mockProvider;
        private Mock<IIdentityService> _identityMockService;
        private IdentityController _controller;

        [SetUp]
        public void Setup()
        {
            _mockProvider = new Mock<ICoreProvider>();
            _identityMockService = new Mock<IIdentityService>();
            _controller = new IdentityController(_mockProvider.Object, _identityMockService.Object);
        }

        [Test]
        public async Task Login_Success_ReturnsToken()
        {
            var email = "DE100001@gmail.com";
            var password = "123456";
            var dummyToken = "DUMMY_TOKEN";
            var loginRequest = new LoginRequest { Email = email, Password = password };
            var loginResponse = new LoginResponse { AccessToken = dummyToken };
            _identityMockService.Setup(repo => repo.LoginAsync(loginRequest)).ReturnsAsync(loginResponse);

            var result = await _controller.LoginAsync(loginRequest);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;

            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<LoginResponse>>(okResult.Value);
            var actionResponseObj = okResult.Value as ActionResponse<LoginResponse>;

            Assert.IsNotNull(actionResponseObj);
            Assert.IsInstanceOf<LoginResponse>(actionResponseObj.Result);
            var loginResponseObj = actionResponseObj.Result as LoginResponse;
            Assert.That((loginResponseObj as LoginResponse)!.AccessToken, Is.EqualTo(dummyToken));
        }

        [Test]
        public void Login_WrongPassword_ThrowsException()
        {
            var code = "DE100001";
            var password = "123456";
            var loginRequest = new LoginRequest { Email = code, Password = password };
            _identityMockService.Setup(repo => repo.LoginAsync(loginRequest)).ThrowsAsync(new DomainException("Wrong password", errorCode: ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.LoginAsync(loginRequest));
            Assert.That(ex.Message, Is.EqualTo("Wrong password"));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
        }

        [Test]
        public async Task GenerateAccounts_Success_ReturnsFileContent()
        {
            var mockFile = new Mock<IFormFile>();

            var fileResultDownloadName = $"AccountListGenerated_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.xlsx";
            byte[] fileBytes = new byte[] { 0x01, 0x02, 0x03 }; // Example byte array
            string contentType = "application/octet-stream";     // Example content type
            var fileResult = new FileContentResult(fileBytes, contentType)
            {
                FileDownloadName = fileResultDownloadName
            };

            _identityMockService.Setup(repo => repo.CreateUsersFromExcelFileAsync(mockFile.Object)).ReturnsAsync(fileResult);

            var result = await _controller.CreateUsersFromExcelFileAsync(mockFile.Object);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;

            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<object>>(okResult.Value);
            var actionResponseObj = okResult.Value as ActionResponse<object>;

            Assert.IsNotNull(actionResponseObj);
            Assert.IsInstanceOf<FileContentResult>(actionResponseObj.Result);
            var loginResponseObj = actionResponseObj.Result as FileContentResult;
            Assert.That(loginResponseObj!.FileDownloadName, Is.EqualTo(fileResultDownloadName));
        }

        [Test]
        public void GenerateAccounts_StudentsExisted_ThrowsException()
        {
            var mockFile = new Mock<IFormFile>();

            var existingStudentCode = "DE170341";

            List<CreateUserRequest> studentListResult = [
                new CreateUserRequest ("FPT student", existingStudentCode, "fpt_student@fpt.edu.vn", UserRole.Student)
                ];

            var excelServiceMock = new Mock<IExcelService>();
            excelServiceMock.Setup(e => e.GetUsersFromExcelFileAsync(mockFile.Object)).ReturnsAsync(studentListResult);

            _identityMockService.Setup(repo => repo.CreateUsersFromExcelFileAsync(mockFile.Object))
                .ThrowsAsync(new DomainException($"User with code '{existingStudentCode}' already exists.", errorCode: ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.CreateUsersFromExcelFileAsync(mockFile.Object));

            Assert.That(ex.Message, Is.EqualTo($"User with code '{existingStudentCode}' already exists."));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
        }

        [Test]
        public async Task GenerateResetPasswordToken_Success_ReturnsTrue()
        {
            var emailRequest = new EmailRequest
            {
                Email = "fpt_student@fpt.edu.vn"
            };
            _identityMockService.Setup(s => s.GenerateResetPasswordTokenAsync(emailRequest.Email)).ReturnsAsync(true);

            var result = await _controller.GenerateResetPasswordToken(emailRequest);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;

            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<bool>>(okResult.Value);
            var actionResponseObj = okResult.Value as ActionResponse<bool>;

            Assert.IsNotNull(actionResponseObj);
            Assert.IsInstanceOf<bool>(actionResponseObj.Result);

            Assert.IsTrue(actionResponseObj.Result);
        }

        [Test]
        public void GenerateResetPasswordToken_EmailDoesNotExist_ThrownException()
        {
            var emailRequest = new EmailRequest
            {
                Email = "fpt_student@fpt.edu.vn"
            };
            _identityMockService.Setup(s => s.GenerateResetPasswordTokenAsync(emailRequest.Email))
                .ThrowsAsync(new DomainException("User does not exist", errorCode: ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.GenerateResetPasswordToken(emailRequest));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
            Assert.That(ex.Message, Is.EqualTo("User does not exist"));
        }

        [Test]
        public async Task ResetPassword_Success_ReturnsTrue()
        {
            var resetPasswordRequest = new ResetPasswordRequest("fpt_student@fpt.edu.vn", "token", "new_password");
            _identityMockService.Setup(s => s.ResetPasswordAsync(resetPasswordRequest)).ReturnsAsync(true);

            var result = await _controller.ResetPassword(resetPasswordRequest);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var okResult = result as OkObjectResult;

            Assert.IsNotNull(okResult);
            Assert.IsInstanceOf<ActionResponse<object>>(okResult.Value);
            var actionResponseObj = okResult.Value as ActionResponse<object>;

            Assert.IsNotNull(actionResponseObj);
            Assert.IsInstanceOf<bool>(actionResponseObj.Result);

            Assert.IsNotNull(actionResponseObj.Result);
            var responseResult = (bool)actionResponseObj.Result;
            Assert.IsTrue(responseResult);
        }

        [Test]
        public void ResetPassword_EmailDoesNotExist_ThrownException()
        {
            var resetPasswordRequest = new ResetPasswordRequest("fpt_student@fpt.edu.vn", "token", "new_password");
            _identityMockService.Setup(s => s.ResetPasswordAsync(resetPasswordRequest))
                .ThrowsAsync(new DomainException("User does not exist", errorCode: ErrorCode.BadRequest));

            var ex = Assert.ThrowsAsync<DomainException>(async () => await _controller.ResetPassword(resetPasswordRequest));
            Assert.That(ex.ErrorCode, Is.EqualTo(ErrorCode.BadRequest));
            Assert.That(ex.Message, Is.EqualTo("User does not exist"));
        }
    }
}