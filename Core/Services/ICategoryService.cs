using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Category;
using Core.ViewModels.Responses.Category;

namespace Core.Services
{
    public interface ICategoryService : IServiceBase<Category, CategoryRequest, CategoryResponse, GetAllCategoryRequest>
    {
        Task CreateOrUpdateAsync(CategoryRequest request);
        Task<bool> DeActiveCategoryAsync(Guid id);
        Task<List<CategoryResponse>> GetAllCategoriesAsync();
    }
}
