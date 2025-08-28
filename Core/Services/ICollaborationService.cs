using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Collaboration;
using Core.ViewModels.Responses.Collaboration;

namespace Core.Services
{
    public interface ICollaborationService : IServiceBase<Collaboration, CollaborationRequest, CollaborationResponse, GetAllCollaborationRequest>
    {
        Task<List<CollaborationResponse>> GetAllByContestIdAsync(Guid contestId);
        Task<List<CollaborationResponse>> GetAllByUserIdAsync(Guid userId);
        Task<CollaborationResponse> CreateCollaborationAsync(CollaborationRequest request);
        Task<bool> DeleteCollaborationAsync(Guid contestId, Guid collaboratorId);
    }
}

