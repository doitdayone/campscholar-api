using CleanBase.Core.Domain.Exceptions;
using Core.Entities;
using Core.Enums;
using Core.ViewModels.Responses.Contest;
using Core.ViewModels.Responses.Leaderboard;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public partial class ContestService
    {
        public async Task<ContestRoleResponse> GetUserContestRoleAsync(Guid contestId)
        {
            var userId = IdentityProvider.Identity.UserId;

            if (IdentityProvider.Identity.Roles.Contains($"{Core.IdentityServer.Constants.Authorization.ApiResource.Instructor}")
                || IdentityProvider.Identity.Roles.Contains($"{Core.IdentityServer.Constants.Authorization.ApiResource.Supporter}"))
            {
                return new ContestRoleResponse
                {
                    Role = ContestRole.Organizer
                };
            }

            var contestRepo = UnitOfWork.GetRepositoryByEntityType<Contest>();
            var contest = await contestRepo
                .Where(c => c.Id == contestId)
                .Include(c => c.Teams!)
                    .ThenInclude(t => t.TeamInvolvements!)
                        .ThenInclude(ti => ti.Member)
                .FirstOrDefaultAsync();

            if (contest == null)
                throw new DomainException("Contest not found");

            var isParticipant = contest.Teams!
                .SelectMany(t => t.TeamInvolvements!)
                .Any(ti => ti.Member != null && ti.Member.Id == userId);

            return new ContestRoleResponse
            {
                Role = isParticipant ? ContestRole.Participant : ContestRole.Spectator
            };
        }

        public async Task<ContestAnalysisResult> GetContestAnalysisAsync(Guid contestId)
        {
            var contestRepo = UnitOfWork.GetRepositoryByEntityType<Contest>();
            var contest = await contestRepo
                .Where(c => c.Id == contestId)
                .Include(c => c.Author)
                .Include(c => c.Problems!)
                    .ThenInclude(p => p.TestCases)
                .Include(c => c.Teams!)
                    .ThenInclude(t => t.TeamInvolvements!)
                        .ThenInclude(ti => ti.Member)
                .FirstOrDefaultAsync();

            if (contest == null)
                throw new DomainException("Contest not found");

            var submissionRepo = UnitOfWork.GetRepositoryByEntityType<SubmissionHistory>();
            var submissions = await submissionRepo
                .Where(s => contest.Problems!.Select(p => p.Id).Contains(s.ProblemId))
                .Include(s => s.User)
                .ToListAsync();

            var bestSubmissions = GetBestSubmissions(submissions);
            var teams = GetTeamStatistics(contest.Teams!, bestSubmissions);
            var statistics = CalculateStatistics(contest, bestSubmissions, teams);

            return MapToContestAnalysisResult(contest, bestSubmissions, teams, statistics);
        }

        private Dictionary<Guid, List<SubmissionHistory>> GetBestSubmissions(List<SubmissionHistory> submissions)
        {
            return submissions!
                .GroupBy(s => new { s.ProblemId, s.UserId })
                .Select(g => g.OrderByDescending(s => s.Score!).ThenBy(s => s.Runtime).First())
                .GroupBy(s => s!.ProblemId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        private List<TeamResult> GetTeamStatistics(IEnumerable<Team> teams, Dictionary<Guid, List<SubmissionHistory>> submissions)
        {
            return teams.Select(team => new TeamResult
            {
                Id = team.Id,
                Name = team.Name ?? "Unknown Team",
                Rank = 0,
                Score = submissions.Values
                    .SelectMany(s => s)
                    .Where(s => team.TeamInvolvements!.Any(ti => ti.Member!.Id == s.UserId))
                    .Sum(s => s.Score),
                ProblemsSolved = submissions.Values.Count(s => s.Any(sub => sub.TotalPassedTestCases > 0)),
                SubmissionsCount = submissions.Values.SelectMany(s => s)
                    .Count(s => team.TeamInvolvements!.Any(ti => ti.Member!.Id == s.UserId)),
                Members = team.TeamInvolvements!.Select(m => new TeamMember
                {
                    Id = m.Member!.Id,
                    Name = m.Member.Name ?? "Unknown Member",
                    IsLeader = m.IsLeader,
                    Avatar = m.Member.AvatarUrl
                }).ToList()
            }).ToList();
        }

        private ContestStatistics CalculateStatistics(Contest contest, Dictionary<Guid, List<SubmissionHistory>> submissions, List<TeamResult> teams)
        {
            return new ContestStatistics
            {
                TotalProblems = contest.Problems?.Count ?? 0,
                SolvedProblems = submissions.Values.Count(s => s.Any(sub => sub.TotalPassedTestCases > 0)),
                AverageScore = teams.Count > 0 ? Math.Round(teams.Average(t => t.Score), 4) : 0.0,
                HighestScore = teams.Count > 0 ? teams.Max(t => t.Score) : 0.0,
                TotalSubmissions = submissions.Values.Sum(s => s.Count),
                LanguagesUsed = submissions.Values
                    .SelectMany(s => s)
                    .GroupBy(s => s.Language.ToString())
                    .ToDictionary(g => g.Key, g => g.Count())
            };
        }

        private ContestAnalysisResult MapToContestAnalysisResult(
            Contest contest,
            Dictionary<Guid, List<SubmissionHistory>> submissions,
            List<TeamResult> teams,
            ContestStatistics statistics)
        {
            return new ContestAnalysisResult
            {
                Contest = new ContestSummary
                {
                    Id = contest.Id,
                    Name = contest.Name ?? "Unknown Contest",
                    StartTime = contest.StartTime.ToString("O"),
                    EndTime = contest.EndTime.ToString("O"),
                    Status = contest.EndTime < DateTime.UtcNow ? "completed" : "ongoing",
                    TotalTeams = contest.Teams?.Count ?? 0,
                    TotalParticipants = contest.Teams?.Sum(t => t.TeamInvolvements?.Count ?? 0) ?? 0,
                    TotalSubmissions = statistics.TotalSubmissions,
                    TeamSize = contest.TeamSize,
                    CreatedBy = contest.Author == null
                        ? new UserSummary { Id = Guid.Empty, Name = "Unknown" }
                        : new UserSummary { Id = contest.Author.Id, Name = contest.Author.Name ?? "Unknown" }
                },
                Problems = contest.Problems?.Select(p => new ProblemSummary
                {
                    Id = p.Id,
                    Name = p.Name ?? "Unnamed Problem",
                    Difficulty = (int)p.DifficultyLevel,
                    FileName = p.ProblemFileName ?? "No file",
                    MaxScore = p.Point ?? 100,
                    IsPublic = p.IsPublic,
                    CreatedBy = p.CreatedBy,
                    LastUpdated = p.UpdatedDate.ToString("O") ?? string.Empty,
                    Type = p.Type.ToString().ToLower()
                }).ToList() ?? new List<ProblemSummary>(),

                Submissions = submissions.Values
                    .SelectMany(s => s)
                    .Select(s => new SubmissionResult
                    {
                        Id = s.Id,
                        ProblemId = s.ProblemId,
                        SubmittedBy = s.User == null
                            ? new UserSummary { Id = Guid.Empty, Name = "Unknown" }
                            : new UserSummary { Id = s.User.Id, Name = s.User.Name ?? "Unknown", Avatar = s.User.AvatarUrl },
                        SubmittedAt = s.CreatedDate.ToString("O"),
                        Status = s.TotalPassedTestCases > 0 ? "accepted" : "failed",
                        PassedTestCases = s.TotalPassedTestCases,
                        TotalTestCases = s.TotalTestCases,
                        Score = Math.Round(s.Score, 4),
                        Language = s.Language.ToString()
                    }).ToList() ?? new List<SubmissionResult>(),

                Teams = teams ?? new List<TeamResult>(),
                Statistics = statistics
            };
        }
    }
}
