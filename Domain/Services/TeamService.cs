using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.IdentityServer.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Team;
using Core.ViewModels.Responses.Team;
using Core.ViewModels.Responses.User;
using IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class TeamService : ServiceBase<Team, TeamRequest, TeamResponse, GetAllTeamRequest>, ITeamService
    {
        private readonly ITeamInvolvementService _teamInvolvementService;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;

        public TeamService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            ITeamInvolvementService teamInvolvementService,
            UserManager<User> userManager,
            IUserService userService) : base(coreProvider, unitOfWork)
        {
            _teamInvolvementService = teamInvolvementService;
            _userManager = userManager;
            _userService = userService;
        }

        protected override IQueryable<Team> ApplyGetByIdOperator(IQueryable<Team> query)
        {
            return query.Include(p => p.TeamInvolvements!).ThenInclude(ti => ti.Member).Include(t => t.Contest);
        }

        protected override IQueryable<Team> ApplyGetAllOperator(IQueryable<Team> query)
        {
            return query.Include(p => p.TeamInvolvements!).ThenInclude(ti => ti.Member).Include(t => t.Contest);
        }

        public async Task<Guid> CreateOrUpdateTeamAsync(TeamRequest request)
        {
            var userId = IdentityProvider.Identity.UserId;

            if (await _teamInvolvementService.IsUserParticipatedAsync(userId, request.ContestId))
            {
                throw new DomainException(message: "Please check your invitation before create team", errorCode: ErrorCode.BadRequest);
            }

            if (await IsExistedTeamNameAsync(request.ContestId, request.Name!))
            {
                throw new DomainException(message: "Team name must be unique", errorCode: ErrorCode.BadRequest);
            }

            var existingTeam = await Repository.FirstOrDefaultAsync(t => t.LeaderId == userId && t.ContestId == request.ContestId);

            if (request.Id is not null)
            {
                if (IsRegistered(existingTeam))
                    throw new DomainException(message: "Action can't be done after registered contest", errorCode: ErrorCode.BadRequest);

                if (existingTeam is not null)
                {
                    Mapper.Map(request, existingTeam);
                    await Repository.UpdateAsync(existingTeam);
                }
                await UnitOfWork.SaveChangesAsync();
                return (Guid)request.Id;
            }

            if (existingTeam is not null)
            {
                throw new DomainException(message: "You already lead a team in this contest", errorCode: ErrorCode.BadRequest);
            }

            var isParticipate = (await _teamInvolvementService.IsUserParticipatedAsync(userId, request.ContestId));

            if (isParticipate)
            {
                throw new DomainException(message: "You already in a team, please leave the old team before create your own team!", errorCode: ErrorCode.BadRequest);
            }

            // Create a new team
            var newTeam = Mapper.Map<Team>(request);
            newTeam.LeaderId = userId;
            await Repository.AddAsync(newTeam);

            // Create a new TeamInvolvement for the team creator
            var teamInvolvementRepository = UnitOfWork.GetRepositoryByEntityType<TeamInvolvement>();
            await teamInvolvementRepository.AddAsync(new TeamInvolvement
            {
                Id = Guid.NewGuid(),
                MemberId = userId,
                IsLeader = true,
                Status = Core.Enums.TeamInvolvementStatus.Accepted,
                TeamId = newTeam.Id
            });

            await UnitOfWork.SaveChangesAsync();
            return newTeam.Id;
        }

        public async Task<bool> IsExistedTeamNameAsync(Guid contestId, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Team name must not be empty", ErrorCode.BadRequest);
            }

            var normalized = name.Trim().ToLower();

            var query = await Repository.GetAllAsync();

            var exists = await query.AnyAsync(t => t.ContestId == contestId && t.Name!.Trim().ToLower().Equals(normalized));

            return exists;
        }

        public async Task<bool> DeleteTeamAsync(Guid id)
        {
            var existingTeam = await Repository.FindAsync(id);
            if (IsRegistered(existingTeam))
                return false;

            if (existingTeam?.LeaderId == IdentityProvider.Identity.UserId)
            {
                await Repository.HardDeleteAsync(existingTeam);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public static bool IsRegistered(Team team)
        {
            return team.ContestRegistrationStatus != ContestRegistrationStatus.None;
        }

        public async Task<List<TeamResponse>> GetTeamsByCurrentUserAsync(Guid userId)
        {
            IQueryable<Team> query = Repository
                .Where(t =>
                    t.Contest != null &&
                    (t.Contest.ParticipantType == ContestParticipantType.Team || t.Contest.TeamSize > 1) &&
                    t.TeamInvolvements != null &&
                    t.TeamInvolvements.Any(ti => ti.MemberId == userId && ti.Status == TeamInvolvementStatus.Accepted)
                )
                .Include(t => t.TeamInvolvements!)
                    .ThenInclude(ti => ti.Member)
                .Include(t => t.Contest);

            var teams = await query
                .OrderBy(t => t.Contest != null ? t.Contest.Status : ContestStatus.Closed)
                .ToListAsync();

            return Mapper.Map<List<TeamResponse>>(teams);
        }

        public async Task<TeamResponse?> GetTeamForContestAsync(Guid userId, Guid contestId)
        {
            var query = Repository
                .Where(t =>
                    t.ContestId == contestId &&
                    t.TeamInvolvements != null &&
                    t.TeamInvolvements.Any(ti => ti.MemberId == userId)
                )
                .Include(t => t.TeamInvolvements!)
                    .ThenInclude(ti => ti.Member)
                .Include(t => t.Contest);

            var team = await query.FirstOrDefaultAsync();
            return team != null ? Mapper.Map<TeamResponse>(team) : null;
        }

        public async Task<bool> RegisterContestAsync(RegisterContestRequest request)
        {
            var userId = IdentityProvider.Identity.UserId;
            if (userId == Guid.Empty)
                throw new DomainException("User not found.", ErrorCode.BadRequest);

            var contestRepo = UnitOfWork.GetRepositoryByEntityType<Contest>();
            var teamRepo = UnitOfWork.GetRepositoryByEntityType<Team>();
            var involvementRepo = UnitOfWork.GetRepositoryByEntityType<TeamInvolvement>();

            var contest = await contestRepo.FindAsync(request.ContestId)
                          ?? throw new DomainException("Contest not found.", ErrorCode.NotFound);

            if (request.IsInvidual)
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());

                var team = new Team
                {
                    Id = Guid.NewGuid(),
                    Name = $"{user!.Name} - {user.Code}",
                    ContestId = contest.Id,
                    LeaderId = userId,
                    ContestRegistrationStatus = ContestRegistrationStatus.Registred,
                };

                await teamRepo.AddAsync(team);

                var involvement = new TeamInvolvement
                {
                    Id = Guid.NewGuid(),
                    MemberId = userId,
                    TeamId = team.Id,
                    IsLeader = true,
                    Status = TeamInvolvementStatus.Accepted
                };

                await involvementRepo.AddAsync(involvement);
            }
            else
            {
                if (!await _teamInvolvementService.CheckIsLeaderAsync(request.TeamId))
                    throw new DomainException("You are not leader.", ErrorCode.BadRequest);

                var teamQuery = await teamRepo.GetAllAsync();
                var team = await teamQuery
                    .Where(t => t.Id == request.TeamId)
                    .Include(t => t.TeamInvolvements)
                    .FirstOrDefaultAsync()
                    ?? throw new DomainException("Team not found.", ErrorCode.NotFound);

                if (team.ContestId != contest.Id)
                    throw new DomainException("Team does not belong to this contest.", ErrorCode.BadRequest);

                int acceptedCount = team.TeamInvolvements?
                    .Count(ti => ti.Status == TeamInvolvementStatus.Accepted) ?? 0;

                if (acceptedCount < contest.TeamSize)
                    throw new DomainException($"Not enough team members. Required: {contest.TeamSize}", ErrorCode.BadRequest);

                team.ContestRegistrationStatus = ContestRegistrationStatus.Registred;
                await teamRepo.UpdateAsync(team);
            }

            await UnitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<UserPreviewInfoResponse>> GetAvailableUsersToInvite(Guid teamId, string? searchKeyword)
        {
            var team = await Repository.Where(t => t.Id == teamId)
                .Include(t => t.Contest!)
                    .ThenInclude(c => c.Teams!)
                        .ThenInclude(t => t.TeamInvolvements)
                .Include(t => t.TeamInvolvements!)
                .ThenInclude(ti => ti.Member)
                .FirstOrDefaultAsync();

            if (team == null || team.Contest == null)
            {
                throw new DomainException("Team not found.", ErrorCode.NotFound);
            }

            var existingMemberIdsInTeam = team.TeamInvolvements!
                .Select(ti => ti.MemberId)
                .Distinct()
                .ToList();

            var existingMemberIdsInContest = team.Contest.Teams!
                .SelectMany(t => t.TeamInvolvements!)
                .Where(ti => ti.Status == TeamInvolvementStatus.Accepted)
                .Select(ti => ti.MemberId)
                .Distinct()
                .ToList();

            var user = await _userService.GetUsersByClaimAsync(JwtClaimTypes.Scope, ApiScope.Read);

            user = user.Where(u => !existingMemberIdsInContest.Union(existingMemberIdsInTeam).Contains(u.Id)).ToList();

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                user = user
                    .Where(u => (!string.IsNullOrEmpty(u.Name) && u.Name.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            user = user.Take(10).ToList();

            return user.Select(u => new UserPreviewInfoResponse
            {
                Id = u.Id,
                Name = u.Name,
                Code = u.Code,
                Email = u.Email ?? string.Empty,
            }).ToList();
        }
    }
}
