using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Extension;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Extensions;
using CleanBase.Core.Filter;
using CleanBase.Core.Services.Core.Base;
using Core.Caching;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.Contest;
using Core.ViewModels.Requests.Notification;
using Core.ViewModels.Responses.Contest;
using Core.ViewModels.Responses.Leaderboard;
using Core.ViewModels.Responses.Notification;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.User;
using Domain.Extensions.Linq;
using Domain.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using NotificationConstant = Core.Constants.Notification;

namespace Domain.Services
{
    public partial class ContestService : ServiceBase<Contest, ContestRequest, ContestRespone, GetAllContestRequest>, IContestService
    {
        private readonly IFilterFactory _filterFactory;
        private readonly ICacheProvider _cacheProvider;
        private readonly INotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public ContestService(ICoreProvider coreProvider,
            IUnitOfWork unitOfWork,
            IFilterFactory filterFactory,
            ICacheProvider cacheProvider,
            INotificationService notificationService,
            IHubContext<NotificationHub> hubContext) : base(coreProvider, unitOfWork)
        {
            _filterFactory = filterFactory;
            _cacheProvider = cacheProvider;
            _notificationService = notificationService;
            _hubContext = hubContext;
        }

        protected override Expression<Func<Contest, bool>> GetFilterExpressionForGetAll(GetAllContestRequest request)
        {
            var query = base.GetFilterExpressionForGetAll(request);
            var filters = request.ContestFilter.BuildFiltersSafely(_filterFactory);

            foreach (var filter in filters)
            {
                var filterExpression = filter.BuildExpression<Contest>();
                query = query == null
                    ? filterExpression
                    : query.AndAlso(filterExpression);
            }

            return query;
        }

        public async Task<ContestRespone> GetContestByIdAsync(Guid id)
        {
            var contest = await Repository.Where(c => c.Id == id)
                            .Include(c => c.Author)
                            .Include(c => c.Problems)
                            .FirstOrDefaultAsync();

            var contestResponse = Mapper.Map<ContestRespone>(contest);

            if (contest != null)
            {
                contestResponse.Problems = contest.Problems != null ? contest.Problems.Select(p => new ProblemResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    DifficultyLevel = p.DifficultyLevel,
                    ProblemFileName = p.ProblemFileName ?? string.Empty,
                    Point = p.Point,
                    ContestId = p.ContestId,
                    ContestName = p.Contest != null ? p.Contest.Name : null,
                    CodeTemplate = p.CodeTemplate,
                    IsPublic = p.IsPublic,
                    CreatedBy = p.CreatedBy,
                    UpdatedDate = p.UpdatedDate,
                    Type = p.Type,
                    DatabaseState = p.DatabaseState,
                    SQLCommand = p.SQLCommand,
                    DataRecord = p.DataRecord,
                    SQLSolution = p.SQLSolution,
                }).ToList() : [];

                contestResponse.TotalProblems = contest.Problems != null ? contest.Problems.Count : 0;
            }

            return contestResponse;
        }

        public async Task<ListResult<ContestRespone>> GetAllContestsAsync(GetAllContestRequest request)
        {
            var result = await FilterContests(request);

            var contests = await result.Queryable.ToListAsync();
            var listResult = new ListResult<Contest>(contests, result.TotalCount)
            {
                Skiped = request.Skip ?? 0,
                PageSize = request.PageSize
            };

            var listResultResponse = new ListResult<ContestRespone>(
                    listResult.Items.Select(c => new ContestRespone
                    {
                        Id = c.Id,
                        Name = c.Name!,
                        StartTime = c.StartTime,
                        EndTime = c.EndTime,
                        Status = c.Status.ToString(),
                        ContestAuthorId = c.ContestAuthorId,
                        TeamSize = c.TeamSize,
                        TotalProblems = c.Problems != null ? c.Problems.Count : 0,
                        RegistrationDeadline = c.RegistrationDeadline,
                        ParticipantType = c.ParticipantType,
                        LandingPageFileName = c.LandingPageFileName,
                        Author = c.Author != null ? new AuthorResponse
                        {
                            Id = c.Author.Id,
                            Name = c.Author.Name,
                        } : null,
                    }
                ), listResult.Total)
            {
                Skiped = listResult.Skiped,
                PageSize = listResult.PageSize
            };

            return listResultResponse;
        }

        public async Task<Guid> CreateOrUpdateAsync(ContestRequest request)
        {
            if (request == null) throw new DomainException(nameof(request), "Request cannot be null.");
            if (request.StartTime >= request.EndTime || request.RegistrationDeadline > request.StartTime) throw new DomainException("Time not valid");
            if (request.Id is not null)
            {
                var existingContest = await Repository.FindAsync(request.Id);
                if (existingContest is not null &&
                    existingContest.ContestAuthorId == IdentityProvider.Identity.UserId)
                {
                    Mapper.Map(request, existingContest);
                    await Repository.UpdateAsync(existingContest);
                }
                await UnitOfWork.SaveChangesAsync();
                return request.Id.Value;
            }

            var newContest = Mapper.Map<Contest>(request);
            newContest.Status = ContestStatus.ComingSoon;
            newContest.ContestAuthorId = IdentityProvider.Identity.UserId;

            await Repository.AddAsync(newContest);
            await UnitOfWork.SaveChangesAsync();

            // update cache data
            var cachedContests = await _cacheProvider.GetCacheValueAsync<List<Contest>>(CacheKey.CachedContests);
            if (cachedContests is not null)
            {
                var existingContest = cachedContests.FirstOrDefault(c => c.Id == newContest.Id);

                if (existingContest is not null)
                {
                    cachedContests.Remove(existingContest);
                    cachedContests.Add(newContest);
                }
                else
                {
                    cachedContests.Add(newContest);
                }

                await _cacheProvider.SetCacheValueAsync(CacheKey.CachedContests, cachedContests, TimeSpan.FromDays(30));
            }
            else
            {
                await _cacheProvider.SetCacheValueAsync<List<Contest>>(CacheKey.CachedContests, [newContest], TimeSpan.FromDays(30));
            }

            return newContest.Id;
        }

        public async Task<bool> DeActiveContestAsync(Guid id)
        {
            var existingContest = await Repository.FindAsync(id);
            if (existingContest?.ContestAuthorId == IdentityProvider.Identity.UserId)
            {
                await Repository.DeleteAsync(existingContest);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        protected override IQueryable<Contest> ApplyGetAllOperator(IQueryable<Contest> query)
        {
            return query.Where(contest => !contest.IsDeleted);
        }

        protected override IQueryable<Contest> ApplyGetByIdOperator(IQueryable<Contest> query)
        {
            return query.Where(contest => !contest.IsDeleted);
        }

        public async Task<bool> IsHappeningContest(Guid contestId)
        {
            var result = await Repository.GetAllAsync()
               .ContinueWith(task => task.Result
               .Include(c => c.Teams)
               .AsNoTracking()
               .FirstOrDefault(x => x.Id == contestId));

            if (result == null)
            {
                throw new ArgumentException("Not Found");
            }
            if (result.Status.Equals(ContestStatus.InProgress))
                return true;
            return false;
        }

        private async Task<(IQueryable<Contest> Queryable, int TotalCount)> FilterContests(GetAllContestRequest request, Guid? authorId = null)
        {
            Expression<Func<Contest, bool>> combinedFilter = problem => true;
            var baseFilter = GetFilterExpressionForGetAll(request);
            combinedFilter = baseFilter != null ? combinedFilter.AndAlso(baseFilter) : combinedFilter;

            if (authorId is not null)
            {
                combinedFilter = combinedFilter.AndAlso(c => c.ContestAuthorId == authorId);
            }

            IQueryable<Contest> query = (await Repository.GetAllAsync())
                .Include(c => c.Author!)
                .Include(c => c.Problems!);

            query = query.Where(combinedFilter);

            request.Asc ??= false;

            query = string.IsNullOrEmpty(request.SortField)
                        ? query.OrderByDescending(p => p.CreatedDate)
                        : query.OrderDynamic(request.SortField, request.Asc.Value);

            var totalCount = await query.CountAsync();

            if (request.PageIndex is not null && request.PageSize > 0)
            {
                var skip = (request.PageIndex - 1) * request.PageSize;
                skip = Math.Max(0, skip.Value);
                query = query.Skip(skip.Value).Take(request.PageSize);
            }

            return (query, totalCount);
        }

        public async Task<TeamLeaderboardResponse> GetTeamLeaderboardAsync(Guid contestId)
        {
            var contest = await this.Repository
                .Where(c => c.Id == contestId)
                .Include(c => c.Problems!)
                .Include(c => c.Teams!)
                    .ThenInclude(t => t.TeamInvolvements!)
                        .ThenInclude(ti => ti.Member)
                .FirstOrDefaultAsync();

            if (contest == null)
                throw new DomainException("Contest not found");

            var teamSize = contest.TeamSize;

            var submissionRepo = UnitOfWork.GetRepositoryByEntityType<SubmissionHistory>();
            var problems = contest.Problems!.ToList();

            var submissions = await submissionRepo
                .Where(s => problems.Select(p => p.Id).Contains(s.ProblemId))
                .Include(s => s.User)
                .ToListAsync();

            var submissionLookup = submissions
                .GroupBy(s => s.ProblemId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var leaderboard = new List<TeamLeaderboardDto>();

            foreach (var team in contest.Teams!)
            {
                var memberIds = team.TeamInvolvements!.Select(ti => ti.Member!.Id).ToList();
                double totalRuntime = 0.0;

                var problemStatuses = problems.Select(problem =>
                {
                    var problemSubs = submissionLookup.ContainsKey(problem.Id)
                        ? submissionLookup[problem.Id].Where(s => memberIds.Contains(s.UserId)).ToList()
                        : new List<SubmissionHistory>();

                    var bestSubmission = problemSubs
                        .OrderByDescending(s => s.Score)
                        .ThenBy(s => s.Runtime)
                        .ThenBy(s => s.TotalMemoryUsageInMB)
                        .FirstOrDefault();

                    var maxScore = problem.Point ?? 100;
                    int totalTests = 0;
                    int passedTests = 0;

                    string status = "not_attempted";
                    double score = 0;

                    if (bestSubmission != null)
                    {
                        score = Math.Round(bestSubmission.Score, 4);
                        status = bestSubmission.TotalPassedTestCases > 0 ? "solved" : "failed";
                        passedTests = bestSubmission.TotalPassedTestCases;
                        totalTests = bestSubmission.TotalTestCases;
                        totalRuntime += bestSubmission.Runtime;
                    }

                    return new ProblemStatusDto
                    {
                        Id = problem.Id,
                        Name = problem.Name,
                        Status = status,
                        Score = score,
                        MaxScore = maxScore,
                        PassedTestCases = passedTests,
                        TotalTestCases = totalTests,
                        LastSubmittedBy = bestSubmission == null ? null : new MemberDto
                        {
                            Id = bestSubmission.User!.Id,
                            Name = bestSubmission.User.Name,
                            IsLeader = team.TeamInvolvements!.Any(ti => ti.Member!.Id == bestSubmission.User.Id && ti.IsLeader),
                            Avatar = bestSubmission.User.AvatarUrl
                        }
                    };
                }).ToList();

                var totalScore = Math.Round(problemStatuses.Sum(p => p.Score), 4);
                var problemsSolved = problemStatuses.Count(p => p.Status == "solved");
                var totalSubmissions = submissions.Count(s => memberIds.Contains(s.UserId));
                var totalTimeFormatted = Math.Round(totalRuntime, 4).ToString("0.0000");

                leaderboard.Add(new TeamLeaderboardDto
                {
                    Id = team.Id,
                    Name = team.Name,
                    Rank = 0,
                    Score = totalScore,
                    ProblemsSolved = problemsSolved,
                    TotalProblems = problems.Count,
                    TotalTime = totalTimeFormatted,
                    TeamSize = teamSize,
                    Submissions = totalSubmissions,
                    Members = team.TeamInvolvements!.Select(m => new MemberDto
                    {
                        Id = m.Member!.Id,
                        Name = m.Member.Name,
                        IsLeader = m.IsLeader,
                        Avatar = m.Member.AvatarUrl
                    }).ToList(),
                    ProblemStatuses = problemStatuses
                });
            }

            leaderboard = leaderboard
                .OrderByDescending(t => t.Score)
                .ThenBy(t => t.Submissions)
                .ThenBy(t => t.TotalTime)
                .ToList();

            for (int i = 0; i < leaderboard.Count; i++)
            {
                leaderboard[i].Rank = i + 1;
            }

            return new TeamLeaderboardResponse
            {
                ContestId = contestId,
                Teams = leaderboard
            };
        }

        public async Task SendNotificationAsync(Guid contestId, NotificationRequest request)
        {
            var senderId = IdentityProvider.Identity.UserId;

            var contest = await Repository
                .Where(c => c.Id == contestId)
                .Include(c => c.Teams!)
                .ThenInclude(t => t.TeamInvolvements)
                .FirstOrDefaultAsync();

            if (contest != null)
            {
                var userIds = contest.Teams!.SelectMany(t => t.TeamInvolvements!.Select(ti => ti.MemberId))
                .ToList();

                var notification = await _notificationService.AddNotificationAsync(senderId, request, contestId: contestId);
                await _notificationService.AddNotificationMappingsAsync(notification.Id, userIds);

                foreach (var userId in userIds)
                {
                    await _hubContext.Clients.Group(userId.ToString())
                        .SendAsync(NotificationConstant.ReceiveNotification, new NotificationResponse
                        {
                            Id = notification.Id,
                            Subject = notification.Subject,
                            ContestId = contestId,
                            CreatedDate = notification.CreatedDate,
                            IsRead = false,
                            Message = notification.Message,
                            ReceiverId = userId,
                            SenderId = senderId,
                        });
                }
            }
        }

        public async Task<List<NotificationHistoryResponse>> GetNotificationHistoriesAsync(Guid contestId)
        {
            return await _notificationService.Get5LatestNotifications(contestId);
        }

        public async Task<int> GetTotalContestsAsync()
        {
            return await (await Repository.GetAllAsync()).CountAsync();
        }

        public async Task<ContestOverviewResponse> GetOverviewAsync(int year)
        {
            var allContests = await Repository
                .Where(c => c.CreatedDate.Year == year)
                .ToListAsync();

            var rawStatusCounts = await Repository
                .Where(c => c.Status == ContestStatus.InProgress || c.Status == ContestStatus.ComingSoon)
                .GroupBy(c => c.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var statusCounts = rawStatusCounts
                .Select(g => new StatusCount
                {
                    Name = g.Status.ToString(),
                    Value = g.Count
                })
                .ToList();

            var monthlyCounts = Enumerable.Range(1, 12).Select(month =>
            {
                var name = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc).ToString("MMM");
                var count = allContests.Count(c => c.CreatedDate.Month == month);
                return new MonthlyCount
                {
                    Name = name,
                    Contests = count
                };
            }).ToList();

            return new ContestOverviewResponse
            {
                StatusCounts = statusCounts,
                MonthlyCounts = monthlyCounts
            };
        }

    }
}