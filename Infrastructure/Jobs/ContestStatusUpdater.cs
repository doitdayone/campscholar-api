using Core.Caching;
using Core.Constants;
using Core.Entities;
using Core.Enums;
using Infrastructure.Context;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Core.BackgroundServices
{
    public class ContestStatusUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ContestStatusUpdater> _logger;

        public ContestStatusUpdater(IServiceScopeFactory scopeFactory, ILogger<ContestStatusUpdater> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var cacheProvider = scope.ServiceProvider.GetRequiredService<ICacheProvider>();

                    try
                    {
                        var isChanged = false;
                        var now = DateTime.UtcNow;

                        var cachedContests = await cacheProvider.GetCacheValueAsync<List<Contest>>(CacheKey.CachedContests) ?? [];
                        var removedContests = new List<Contest>();

                        foreach (var contest in cachedContests)
                        {
                            if (contest.Status == ContestStatus.ComingSoon && contest.StartTime <= now)
                            {
                                contest.Status = ContestStatus.InProgress;
                                dbContext.Update(contest);
                                isChanged = true;
                            }

                            else if (contest.Status == ContestStatus.InProgress && contest.EndTime <= now)
                            {
                                contest.Status = ContestStatus.Closed;
                                dbContext.Update(contest);
                                isChanged = true;
                            }

                            else if (contest.Status == ContestStatus.Closed && contest.EndTime <= now.AddDays(-5))
                            {
                                contest.IsDeleted = true;
                                dbContext.Update(contest);
                                removedContests.Add(contest);
                                isChanged = true;
                            }
                        }

                        var remainingTimeToLive = await cacheProvider.GetTimeToLiveAsync(CacheKey.CachedContests);
                        bool shouldResetCache = remainingTimeToLive.HasValue && remainingTimeToLive.Value < TimeSpan.FromDays(1);

                        if (isChanged || shouldResetCache)
                        {
                            await dbContext.SaveChangesAsync(stoppingToken);
                            await cacheProvider.SetCacheValueAsync(CacheKey.CachedContests, cachedContests.Except(removedContests), TimeSpan.FromDays(30));
                            _logger.LogInformation("Cache updated. {RemainingCount} contests remaining. {RemovedCount} contests removed.", cachedContests.Count, removedContests.Count);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "An unexpected error occurred: {Message}", ex.Message);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // Runs every 5 seconds
            }
        }

    }
}