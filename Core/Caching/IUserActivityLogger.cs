namespace Core.Caching
{
    public interface IUserActivityLogger
    {
        Task LogActivityAsync(Guid userId);
        Task<List<Guid>> GetActiveUsersAsync(DateTime date);
    }
}
