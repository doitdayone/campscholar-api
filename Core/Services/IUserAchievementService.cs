using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.UserAchievement;
using Core.ViewModels.Responses.UserAchievement;

namespace Core.Services
{
    public interface IUserAchievementService : IServiceBase<UserAchievement, UserAchievementRequest, UserAchievementResponse, GetAllUserAchievementRequest>
    {
        Task<List<UserAchievementResponse>> GetAchievementsByUserIdAsync(Guid userId);
    }
}
