using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Category;
using Core.ViewModels.Responses.Category;
using Core.ViewModels.Responses.Topic;

namespace Core.ViewModels.Profiles
{
    public class CategoryProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<CategoryRequest, Category>();
            CreateMap<Category, CategoryResponse>();
            CreateMap<ListResult<Category>, ListResult<CategoryResponse>>();
        }
    }
}
