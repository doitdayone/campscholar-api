using Core.Entities;
using Core.ViewModels.Requests.User;
using Core.ViewModels.Responses;
using Core.ViewModels.Responses.User;

namespace Core.Services
{
    public interface IUserService
    {
        Task<UserResponse?> GetUserByIdAsync(Guid id);
        Task<List<User>> GetFilteredUsers(Func<User, bool> predicate);
        Task<UserProfileResponse> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request);
        Task<int> GetTotalUsersAsync();
        Task<List<DailyCount>> GetDailyActiveUsersAsync(DateTime from, DateTime to);
        Task<List<TopInstructorResponse>> GetTopInstructorsAsync(DateTime from, DateTime to);
        Task<List<User>> GetUsersByClaimAsync(string claimType, string claimValue);
    }
}
