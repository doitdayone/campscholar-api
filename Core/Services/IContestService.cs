using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Generic;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Contest;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Responses.Contest;
using Core.ViewModels.Responses.Leaderboard;
using Core.ViewModels.Responses.Notification;

namespace Core.Services
{
    public interface IContestService : IServiceBase<Contest, ContestRequest, ContestRespone, GetAllContestRequest>
    {
        public Task<ContestRespone> GetContestByIdAsync(Guid id);
        public Task<ListResult<ContestRespone>> GetAllContestsAsync(GetAllContestRequest request);
        public Task<Guid> CreateOrUpdateAsync(ContestRequest request);
        public Task<bool> DeActiveContestAsync(Guid id);
        public Task<bool> IsHappeningContest(Guid contestId);
        public Task<TeamLeaderboardResponse> GetTeamLeaderboardAsync(Guid contestId);
        Task<ContestAnalysisResult> GetContestAnalysisAsync(Guid contestId);
        public Task<ContestRoleResponse> GetUserContestRoleAsync(Guid contestId);
        public Task SendNotificationAsync(Guid contestId, NotificationRequest request);
        public Task<List<NotificationHistoryResponse>> GetNotificationHistoriesAsync(Guid contestId);
        Task<int> GetTotalContestsAsync();
        Task<ContestOverviewResponse> GetOverviewAsync(int year);

    }
}
