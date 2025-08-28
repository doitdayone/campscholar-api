using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Requests.TeamInvolvement;
using Core.ViewModels.Responses.Notification;
using Core.ViewModels.Responses.TeamInvolvement;
using Domain.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NotificationConstant = Core.Constants.Notification;
using SystemConstant = Core.Constants.System;

namespace Domain.Services
{
    public class TeamInvolvementService : ServiceBase<TeamInvolvement, TeamInvolvementRequest, TeamInvolvementResponse, GetAllTeamInvolvementRequest>, ITeamInvolvementService
    {
        private readonly IHubContext<TeamHub> _teamHubContext;
        private readonly IHubContext<NotificationHub> _notificationHubContext;
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;
        private readonly IContestService _contestService;
        private readonly IRepository<Team> _teamRepository;
        private readonly IRepository<Contest> _contestRepository;
        public TeamInvolvementService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            IContestService contestService,
            IHubContext<TeamHub> teamHubContext,
            IHubContext<NotificationHub> notificationHubContext,
            INotificationService notificationService,
            IUserService userService) : base(coreProvider, unitOfWork)
        {
            _contestService = contestService;
            _teamRepository = UnitOfWork.GetRepositoryByEntityType<Team>();
            _contestRepository = UnitOfWork.GetRepositoryByEntityType<Contest>();
            _teamHubContext = teamHubContext;
            _notificationHubContext = notificationHubContext;
            _notificationService = notificationService;
            _userService = userService;
        }

        public async Task<List<TeamInvolvementResponse>> GetPendingInvitationsAsync(Guid userId)
        {
            var invitations = await (await Repository.GetAllAsync())
                .Include(ti => ti.Team!)
                .ThenInclude(t => t.Contest!)
                .Where(ti => ti.MemberId == userId && ti.Status == TeamInvolvementStatus.Pending)
                .ToListAsync();

            return Mapper.Map<List<TeamInvolvementResponse>>(invitations);
        }



        public async Task<bool> CheckIsLeaderAsync(Guid teamId)
        {
            if (teamId == Guid.Empty)
                throw new DomainException("Invalid team ID.", ErrorCode.BadRequest);

            var leaderInvolvement = await Repository.FirstOrDefaultAsync(x => x.TeamId == teamId && x.IsLeader);
            if (leaderInvolvement == null)
            {
                throw new DomainException("Involvement not found.", ErrorCode.NotFound);
            }

            var currentUserId = IdentityProvider.Identity.UserId;

            if (leaderInvolvement.MemberId != currentUserId)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> CheckNoDuplicateMemberIdAsync(Guid teamId, Guid memberId)
        {
            if (teamId == Guid.Empty || memberId == Guid.Empty)
                throw new DomainException("Invalid team or member ID.", ErrorCode.BadRequest);

            var existingInvolvement = await Repository.FirstOrDefaultAsync(
                x => x.TeamId == teamId && x.MemberId == memberId && !x.IsDeleted);

            if (existingInvolvement != null)
            {
                if (existingInvolvement.Status == TeamInvolvementStatus.Accepted)
                {
                    throw new DomainException("This member is already part of the team .", ErrorCode.BadRequest);
                }
                throw new DomainException("Wait until this user response your invitation", ErrorCode.BadRequest);
            }

            return true;
        }

        public async Task<bool> DeleteTeamInvolvementAsync(TeamInvolvementRequest request)
        {
            var existingInvolvement = await Repository.FindAsync(request.TeamId, request.MemberId);

            var currentTeam = await _teamRepository.FindAsync(request.TeamId);
            if (TeamService.IsRegistered(currentTeam))
                return false;

            var happeningConstest = await _contestService.IsHappeningContest(currentTeam.ContestId);
            if (happeningConstest || request.MemberId == currentTeam.LeaderId)
                return false;

            if (!happeningConstest && existingInvolvement != null)
            {
                await Repository.HardDeleteAsync(existingInvolvement);
                await UnitOfWork.SaveChangesAsync();

                var leavedMember = await _userService.GetUserByIdAsync(request.MemberId);

                await SendNotificationToOtherMembers(request.TeamId, request.MemberId, "Leave Team", $"User {leavedMember?.Name} leaved the team {currentTeam.Name}!");

                return true;
            }
            return false;
        }

        public async Task<bool> IsUserParticipatedAsync(Guid userId, Guid contestId)
        {
            try
            {
                var result = await Repository.GetAll()
                          .Include(ti => ti.Team)
                          .ThenInclude(team => team!.Contest)
                          .AnyAsync(ti =>
                              ti.MemberId == userId &&
                              ti.Team!.ContestId == contestId
                          );
                return result;
            }
            catch (DomainException)
            {
                throw new DomainException("User is not participating in this contest ");
            }
        }

        public async Task<bool> IsUserParticipatedAsync(TeamInvolvementRequest request)
        {
            if (request == null || request.TeamId == Guid.Empty)
                throw new DomainException("Invalid team request", ErrorCode.BadRequest);

            var userId = request.MemberId;

            var query = (await Repository.GetAllAsync())
                .Include(ti => ti.Team!)
                .ThenInclude(team => team.Contest!);

            var contestId = await query
                .Where(ti => ti.TeamId == request.TeamId)
                .Select(ti => ti.Team!.ContestId)
                .FirstOrDefaultAsync();

            if (contestId == Guid.Empty)
                throw new DomainException("Team does not belong to any contest", ErrorCode.NotFound);

            var isParticipated = await query
                .AnyAsync(ti => ti.MemberId == userId && ti.Team!.ContestId == contestId && ti.Status == TeamInvolvementStatus.Accepted);

            return isParticipated;
        }

        private async Task<TeamInvolvement> IsInvited(TeamInvolvementRequest request)
        {
            var involvement = await Repository.Where(t => t.TeamId == request.TeamId && t.MemberId == request.MemberId)
                .Include(ti => ti.Team)
                .FirstOrDefaultAsync();
            var currentUserId = IdentityProvider.Identity.UserId;
            if (involvement == null || involvement.MemberId != currentUserId)
            {
                throw new DomainException(message: "Only the invited member can accept or reject.", errorCode: ErrorCode.UnAuthorized);
            }
            return involvement;
        }

        public async Task AcceptAsync(TeamInvolvementRequest request)
        {
            var involvement = await IsInvited(request);

            var contest = await _contestRepository
                .Where(c => c.Id == involvement.Team!.ContestId)
                .Include(c => c.Teams!)
                .ThenInclude(t => t.TeamInvolvements)
                .FirstOrDefaultAsync();

            if (contest != null)
            {
                var teamsGroupedByMemberId = contest.Teams!
                    .SelectMany(t => t.TeamInvolvements!)
                    .GroupBy(ti => ti.MemberId);

                var memberAlreadyRegistered = teamsGroupedByMemberId.Any(g =>
                g.Key == request.MemberId
                && g.Any(t => t.TeamId != request.TeamId && t.Status == TeamInvolvementStatus.Accepted));

                if (memberAlreadyRegistered)
                {
                    await Repository.HardDeleteAsync(involvement);
                    await UnitOfWork.SaveChangesAsync();
                    throw new DomainException("You already joined in another team!", ErrorCode.BadRequest);
                }
            }

            involvement.Status = TeamInvolvementStatus.Accepted;
            await Repository.UpdateAsync(involvement);
            await UnitOfWork.SaveChangesAsync();

            var currentTeam = await _teamRepository.FindAsync(request.TeamId);
            var joinedMember = await _userService.GetUserByIdAsync(request.MemberId);

            await SendNotificationToOtherMembers(request.TeamId, request.MemberId, "Join Team", $"User {joinedMember?.Name} joined the team {currentTeam.Name}!");
        }

        public async Task DeclineAsync(TeamInvolvementRequest request)
        {
            var involvement = await IsInvited(request);

            await Repository.HardDeleteAsync(involvement);
            await UnitOfWork.SaveChangesAsync();

            var currentTeam = await _teamRepository.FindAsync(request.TeamId);
            var joinedMember = await _userService.GetUserByIdAsync(request.MemberId);

            await SendNotificationToOtherMembers(request.TeamId, request.MemberId, "Decline Team Invitation", $"User {joinedMember?.Name} declined the invitation from team {currentTeam.Name}!");
        }

        public async Task SendNotificationToTargetMember(Guid teamId, Guid memberId, string subject, string message)
        {
            var notificationRequest = new NotificationRequest
            {
                Subject = subject,
                Message = message
            };
            var notification = await _notificationService.AddNotificationAsync(new Guid(SystemConstant.AdminId), notificationRequest, teamId: teamId);
            await _notificationService.AddNotificationMappingAsync(notification.Id, memberId);

            await _notificationHubContext.Clients.Group(memberId.ToString())
                .SendAsync(NotificationConstant.ReceiveNotification, new NotificationResponse
                {
                    Id = notification.Id,
                    Subject = notification.Subject,
                    TeamId = teamId,
                    CreatedDate = notification.CreatedDate,
                    IsRead = false,
                    Message = notification.Message,
                    ReceiverId = memberId,
                    SenderId = new Guid(SystemConstant.AdminId),
                });

            await _teamHubContext.Clients.Group(teamId.ToString()).SendAsync("OnUpdateTeamInvolvement");
        }

        private async Task SendNotificationToOtherMembers(Guid teamId, Guid memberId, string subject, string message)
        {
            var remainingTeamMemberIds = await Repository
            .Where(i => i.TeamId == teamId && i.MemberId != memberId)
            .Select(i => i.MemberId)
                .ToListAsync();

            var notificationRequest = new NotificationRequest
            {
                Subject = subject,
                Message = message
            };
            var notification = await _notificationService.AddNotificationAsync(new Guid(SystemConstant.AdminId), notificationRequest, teamId: teamId);
            await _notificationService.AddNotificationMappingsAsync(notification.Id, remainingTeamMemberIds);

            foreach (var userId in remainingTeamMemberIds)
            {
                await _notificationHubContext.Clients.Group(userId.ToString())
                .SendAsync(NotificationConstant.ReceiveNotification, new NotificationResponse
                {
                    Id = notification.Id,
                    Subject = notification.Subject,
                    TeamId = teamId,
                    CreatedDate = notification.CreatedDate,
                    IsRead = false,
                    Message = notification.Message,
                    ReceiverId = userId,
                    SenderId = new Guid(SystemConstant.AdminId),
                });
            }

            await _teamHubContext.Clients.Group(teamId.ToString()).SendAsync("OnUpdateTeamInvolvement");
        }
    }
}
