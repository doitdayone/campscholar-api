using Azure.Core;
using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Entities;
using Core.IdentityServer.Constants.Authorization;
using Core.Services;
using Core.ViewModels.Requests.Collaboration;
using Core.ViewModels.Responses.Collaboration;
using DevExpress.Utils.Filtering;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Domain.Services
{
    public class CollaborationService : ServiceBase<Collaboration, CollaborationRequest, CollaborationResponse, GetAllCollaborationRequest>, ICollaborationService
    {
        private readonly UserManager<User> _userManager;
        private readonly IRepository<Contest> _contestRepository;
        public CollaborationService(ICoreProvider coreProvider, IUnitOfWork unitOfWork, UserManager<User> userManager)
            : base(coreProvider, unitOfWork)
        {
            _userManager = userManager;
            _contestRepository = UnitOfWork.GetRepositoryByEntityType<Contest>();
        }

        public async Task<List<CollaborationResponse>> GetAllByContestIdAsync(Guid contestId)
        {
            var collaborations = await Repository
                .Where(c => c.ContestId == contestId)
                .ToListAsync();

            return Mapper.Map<List<CollaborationResponse>>(collaborations);
        }

        public async Task<List<CollaborationResponse>> GetAllByUserIdAsync(Guid userId)
        {
            var collaborations = await Repository
                .Where(c => c.CollaboratorId == userId)
                .ToListAsync();

            return Mapper.Map<List<CollaborationResponse>>(collaborations);
        }

        public async Task<bool> DeleteCollaborationAsync(Guid contestId, Guid collaboratorId)
        {
            var contest = await _contestRepository.FindAsync(contestId);
            if (contest == null)
            {
                throw new DomainException("Contest is not exist", ErrorCode.BadRequest);
            }

            var userId = IdentityProvider.Identity.UserId;
            if (userId != contest.ContestAuthorId && userId != contest.CreatedBy && userId != collaboratorId)
            {
                throw new DomainException("You do not have authorization to deactive this collaboration", ErrorCode.BadRequest);
            }

            var collaboration = await Repository
                .Where(c => c.ContestId == contestId && c.CollaboratorId == collaboratorId)
                 .FirstOrDefaultAsync();

            if (collaboration == null || collaboration.IsDeleted)
            {
                throw new DomainException("Collaboration not found or already deactivated.", ErrorCode.NotFound);
            }

            await Repository.HardDeleteAsync(collaboration);
            await UnitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CheckCollaborativeAuthorizationAsync(Guid contestId)
        {
            var userId = IdentityProvider.Identity.UserId;
            var contest = await _contestRepository.FindAsync(contestId);

            if (contest == null)
            {
                throw new DomainException("Contest is not exist", ErrorCode.BadRequest);
            }

            if (userId == contest.ContestAuthorId || userId == contest.CreatedBy)
                return true;

            var existCollaboration = await Repository.FindAsync(contestId, userId);

            return existCollaboration != null;
        }

        public async Task<CollaborationResponse> CreateCollaborationAsync(CollaborationRequest request)
        {   
            if(!(await CheckCollaborativeAuthorizationAsync(request.ContestId)))
            {
                throw new DomainException("You do not have authorization in this contest", ErrorCode.BadRequest);
            }

            bool isInstructor = await CheckIfUserIsInstructorAsync(request.CollaboratorId);
            if (!isInstructor)
            {
                throw new DomainException("Only users with Instructor permissions can be added in collaborations.", ErrorCode.BadRequest);
            }

            var existingCollaboration = await Repository
                .Where(c => c.ContestId == request.ContestId && c.CollaboratorId == request.CollaboratorId)
                .FirstOrDefaultAsync();

            if (existingCollaboration != null)
            {
                if (existingCollaboration.IsDeleted)
                {
                    existingCollaboration.IsDeleted = false;
                    await Repository.UpdateAsync(existingCollaboration);
                    await UnitOfWork.SaveChangesAsync();
                    return Mapper.Map<CollaborationResponse>(existingCollaboration);
                }

                throw new DomainException("Collaboration already exists.", ErrorCode.BadRequest);
            }

            var collaboration = Mapper.Map<Collaboration>(request);
            await Repository.AddAsync(collaboration);
            await UnitOfWork.SaveChangesAsync();

            return Mapper.Map<CollaborationResponse>(collaboration);
        }

        private async Task<bool> CheckIfUserIsInstructorAsync(Guid userId)
        {
            IList<Claim> claims = await GetUserClaimsAsync(userId);
            return claims.Any(c => c.Value == ApiScope.InstructorWrite);
        }

        private async Task<IList<Claim>> GetUserClaimsAsync(Guid userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                return new List<Claim>(); 
            }
            return await _userManager.GetClaimsAsync(user);
        }

    }
}
