using CleanBase.Core.Api.Controllers;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using CleanBase.Core.ViewModels.Response;
using CleanBase.Core.ViewModels.Response.Generic;
using Core.Entities;
using Core.Identity.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Category;
using Core.ViewModels.Responses.Category;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIs.Controllers
{
    [Route("api/categories")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class CategoryController : CRUDBaseController<Category, CategoryRequest, CategoryResponse, GetAllCategoryRequest, ICategoryService>
    {
        public CategoryController(ICoreProvider coreProvider, ICategoryService service) : base(coreProvider, service)
        {
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<CategoryResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            return await GetByIdInternal(id);
        }

        [HttpPut]
        [Authorize(
        AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
        Policy = ApiPolicy.AdminWriteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<CategoryResponse>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> CreateOrUpdate([FromBody] CategoryRequest entity)
        {
            await Service.CreateOrUpdateAsync(entity);
            return CreateSuccessResult("Action Success");
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ActionResponse<ListResult<CategoryResponse>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> GetAllCategories()
        {
            var result = await Service.GetAllCategoriesAsync();
            return CreateSuccessResult(result);
        }

        [HttpDelete("{id}")]
        [Authorize(
           AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
           Policy = ApiPolicy.AdminDeleteAccess
        )]
        [ProducesResponseType(typeof(ActionResponse<bool>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(FailActionResponse), (int)HttpStatusCode.BadRequest)]
        public virtual async Task<IActionResult> DeActive(Guid id)
        {
            var isDeleted = await Service.DeActiveCategoryAsync(id);
            if (isDeleted)
            {
                return CreateSuccessResult("Action Success");
            }
            return CreateSuccessResult("Action Failed");
        }
    }
}
