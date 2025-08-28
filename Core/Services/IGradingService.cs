using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Grading;
using Core.ViewModels.Responses.Grading;
using System.Linq.Expressions;

namespace Core.Services
{
    public interface IGradingService : IServiceBase<Grading, GradingRequest, GradingResponse, GetAllGradingRequest>
    {
        public Task<GradingResponse> CreateOrUpdateGradingAsync(GradingRequest request);
        public Task<int> GetTotalFilteredGradingsAsync(Expression<Func<Grading, bool>> predicate);
    }
}
