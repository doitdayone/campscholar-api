using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Grading;
using Core.ViewModels.Responses.Grading;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Domain.Services
{

    public class GradingService : ServiceBase<Grading, GradingRequest, GradingResponse, GetAllGradingRequest>, IGradingService
    {
        public GradingService(ICoreProvider coreProvider, IUnitOfWork unitOfWork) : base(coreProvider, unitOfWork)
        {
        }

        public async Task<GradingResponse> CreateOrUpdateGradingAsync(GradingRequest request)
        {
            var grading = await (await Repository.GetAllAsync())
                                .Include(g => g.Submission)
                                .FirstOrDefaultAsync(g => g.SubmissionId == request.SubmissionId);
            var currentUserId = IdentityProvider.Identity.UserId;

            if (grading == null)
            {
                grading = Mapper.Map<Grading>(request);
                grading.CreatedBy = currentUserId;
                grading.UpdatedBy = currentUserId;
                await Repository.AddAsync(grading);
            }
            else
            {
                if (grading.CreatedBy != currentUserId)
                    throw new DomainException(message: "Don't have authorization", errorCode: ErrorCode.UnAuthorized);

                grading.GradedById = request.GradedById;
                grading.IsPassed = request.IsPassed;
                grading.GradingMethod = request.GradingMethod;
                grading.Runtime = request.Runtime;
                grading.Score = request.Score;

                await Repository.UpdateAsync(grading);
            }

            await UnitOfWork.SaveChangesAsync();

            return Mapper.Map<GradingResponse>(grading);
        }

        public async Task<int> GetTotalFilteredGradingsAsync(Expression<Func<Grading, bool>> predicate)
        {
            return await (await Repository.GetAllAsync())
                            .Include(g => g.Submission)
                            .Where(predicate)
                            .Distinct()
                            .CountAsync();
        }
    }
}
