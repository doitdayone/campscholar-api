using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.ClassroomTopic;
using Core.ViewModels.Responses.ClassroomTopic;

namespace Core.Services
{
    public interface IClassroomTopicService : IServiceBase<ClassroomTopic, ClassroomTopicRequest, ClassroomTopicResponse, GetAllClassroomTopicRequest>
    {
        Task AssignTopicToClassroomAsync(Guid classroomId, AssignTopicToClassroomRequest request);
        Task<bool> RemoveClassroomFromTopicAsync(Guid classroomId, Guid topicId);
    }
}
