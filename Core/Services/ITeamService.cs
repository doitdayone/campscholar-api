using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Team;
using Core.ViewModels.Responses.Team;
using Core.ViewModels.Responses.User;

namespace Core.Services
{
    public interface ITeamService : IServiceBase<Team, TeamRequest, TeamResponse, GetAllTeamRequest>
    {
        public Task<Guid> CreateOrUpdateTeamAsync(TeamRequest request);
        public Task<bool> DeleteTeamAsync(Guid id);
        public Task<List<UserPreviewInfoResponse>> GetAvailableUsersToInvite(Guid teamId, string? searchKeyword);
        public Task<TeamResponse?> GetTeamForContestAsync(Guid userId, Guid contestId);
        public Task<List<TeamResponse>> GetTeamsByCurrentUserAsync(Guid userId);
        public Task<bool> RegisterContestAsync(RegisterContestRequest request);
    }
}
