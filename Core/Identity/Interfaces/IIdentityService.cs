using CleanBase.Core.Domain.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Identity;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses.Identity;
using Core.ViewModels.Responses.User;
using Microsoft.AspNetCore.Http;

namespace Core.Identity.Interfaces
{
    public interface IIdentityService
    {
        Task<User?> FindUserAsync(FindUserRequest request);
        Task<object> CreateUserAsync(CreateUserRequest request);
        Task<object> CreateUsersFromExcelFileAsync(IFormFile file);
        Task<bool> GenerateEmailVerificationTokenAsync(string email);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<object> VerifyEmailAsync(VerifyEmailRequest request);
        Task<bool> GenerateResetPasswordTokenAsync(string email);
        Task<object> ResetPasswordAsync(ResetPasswordRequest request);
        Task<object> ChangePasswordAsync(ChangePasswordRequest request);
        Task<object> DeleteUserAsync(FindUserRequest request);
        Task<ListResult<AccountResponse>> GetUsersAsync(GetAllAccountRequest request);
        Task<object> DeActiveUserAsync(FindUserRequest request);
        Task<object> RestoreUserAsync(FindUserRequest request);
    }

}
