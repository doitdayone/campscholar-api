using Core.Caching;
using StackExchange.Redis;

namespace Infrastructure.Caching.Redis
{
    public class RedisUserActivityLogger : IUserActivityLogger
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisUserActivityLogger(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        private string GetKey(DateTime date) => $"UserActivity:{date:yyyy-MM-dd}";

        public async Task LogActivityAsync(Guid userId)
        {
            var db = _redis.GetDatabase();
            var key = GetKey(DateTime.UtcNow.Date);
            await db.SetAddAsync(key, userId.ToString());
            await db.KeyExpireAsync(key, TimeSpan.FromDays(30)); // Expire in 30 days
        }

        public async Task<List<Guid>> GetActiveUsersAsync(DateTime date)
        {
            var db = _redis.GetDatabase();
            var key = GetKey(date.Date);
            var members = await db.SetMembersAsync(key);
            return members.Select(x => Guid.Parse(x)).ToList();
        }
    }
}
