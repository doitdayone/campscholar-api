using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using Core.Entities;
using Core.Services;
using Microsoft.EntityFrameworkCore;

public class ProblemCategoryService : IProblemCategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<ProblemCategory> _repository;

    public ProblemCategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _repository = unitOfWork.GetRepositoryByEntityType<ProblemCategory>();
    }

    public async Task AddProblemCategoryAsync(Guid problemId, Guid categoryId)
    {
        var problemCategory = new ProblemCategory
        {
            ProblemId = problemId,
            CategoryId = categoryId
        };

        await _repository.AddAsync(problemCategory);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> RemoveProblemCategoryAsync(Guid problemId, Guid categoryId)
    {
        var problemCategory = await _repository
            .Where(pc => pc.ProblemId == problemId && pc.CategoryId == categoryId)
            .SingleOrDefaultAsync();

        if (problemCategory != null)
        {
            await _repository.DeleteAsync(problemCategory);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
        return false;
    }

    public async Task UpdateProblemCategoriesAsync(Guid problemId, List<Guid> categoryIds)
    {
        var existingProblemCategories = await _repository
            .Where(pc => pc.ProblemId == problemId)
            .ToListAsync();

        foreach (var pc in existingProblemCategories)
        {
            if (!categoryIds.Contains(pc.CategoryId))
            {
                await _repository.DeleteAsync(pc);
            }
        }

        foreach (var categoryId in categoryIds)
        {
            if (!existingProblemCategories.Any(pc => pc.CategoryId == categoryId))
            {
                var problemCategory = new ProblemCategory
                {
                    ProblemId = problemId,
                    CategoryId = categoryId
                };

                await _repository.AddAsync(problemCategory);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }


    public async Task<List<Guid>> GetCategoryIdsByProblemIdAsync(Guid problemId)
    {
        var categoryIds = await _repository
            .Where(pc => pc.ProblemId == problemId)
            .Select(pc => pc.CategoryId)
            .ToListAsync();

        return categoryIds;
    }
}
