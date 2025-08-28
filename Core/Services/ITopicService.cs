using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Topic;
using Core.ViewModels.Responses.Topic;

namespace Core.Services
{
    public interface ITopicService : IServiceBase<Topic, TopicRequest, TopicResponse, GetAllTopicRequest>
    {
        Task<TopicResponse> CreateOrUpdateAsync(TopicRequest request);
        Task<bool> DeActiveTopicAsync(Guid id);
        Task<List<TopicResponse>> GetTopicsByClassroomAsync(Guid classroomId);
        Task<ListResult<TopicResponse>> GetTopicsByInstructorAsync(Guid instructorId, GetAllTopicRequest request);
        Task<TopicResponse?> GetTopicDetailsByIdAsync(Guid id);
        Task<ListResult<TopicResponse>> GetAssignableTopicsAsync(Guid classroomId, GetAllTopicRequest request);
    }
}
