namespace Core.Caching.Strategies.Provider
{
    public class ProviderCacheStrategy : ICacheStrategy<Guid>
    {
        public Task<string> GetKeyAsync(Guid id) => Task.FromResult($"Provider_{id}");
    }
}
