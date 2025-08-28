namespace Core.Services
{
    public interface IProblemCategoryService
    {
        Task AddProblemCategoryAsync(Guid problemId, Guid categoryId);
        Task<bool> RemoveProblemCategoryAsync(Guid problemId, Guid categoryId);
        Task UpdateProblemCategoriesAsync(Guid problemId, List<Guid> categoryIds);
        Task<List<Guid>> GetCategoryIdsByProblemIdAsync(Guid problemId);
    }
}
