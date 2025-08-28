using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Category;
using Core.ViewModels.Responses.Category;
using DevExpress.Data.ODataLinq.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class CategoryService : ServiceBase<Category, CategoryRequest, CategoryResponse, GetAllCategoryRequest>, ICategoryService
    {
        public CategoryService(ICoreProvider coreProvider, IUnitOfWork unitOfWork) : base(coreProvider, unitOfWork)
        {
        }

        public async Task<List<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await (await Repository.GetAllAsync())
                .OrderBy(c => c.Name)
                .ToListAsync();

            return Mapper.Map<List<CategoryResponse>>(categories);
        }

        public async Task CreateOrUpdateAsync(CategoryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new DomainException("Category name should not be empty");

            if (request!.Id is not null)
            {
                var existingCategory = await Repository.FindAsync(request.Id);
                if (existingCategory is not null)
                {
                    existingCategory = Mapper.Map<Category>(request);
                    await Repository.UpdateAsync(existingCategory);
                }
                await UnitOfWork.SaveChangesAsync();
                return;
            }

            var newCategory = Mapper.Map<Category>(request);
            await Repository.AddAsync(newCategory);
            await UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeActiveCategoryAsync(Guid id)
        {
            var existingCategory = await Repository.FindAsync(id);
            if (existingCategory is not null)
            {
                await Repository.DeleteAsync(existingCategory);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
