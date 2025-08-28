using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.TeamInvolvement;
using Core.ViewModels.Responses.TeamInvolvement;

namespace Core.Services
{
    public interface ITeamInvolvementService : IServiceBaseCore<TeamInvolvement, TeamInvolvementRequest, GetAllTeamInvolvementRequest>
    {
        public Task AcceptAsync(TeamInvolvementRequest request);
        public Task<bool> CheckIsLeaderAsync(Guid teamId);
        public Task<bool> CheckNoDuplicateMemberIdAsync(Guid teamId, Guid memberId);
        public Task DeclineAsync(TeamInvolvementRequest request);
        public Task<bool> DeleteTeamInvolvementAsync(TeamInvolvementRequest request);
        public Task<bool> IsUserParticipatedAsync(Guid userId, Guid contestId);
        public Task<bool> IsUserParticipatedAsync(TeamInvolvementRequest request);
        public Task<List<TeamInvolvementResponse>> GetPendingInvitationsAsync(Guid userId);
        public Task SendNotificationToTargetMember(Guid teamId, Guid memberId, string subject, string message);
    }
}
