using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Constants;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.ClassroomTopic;
using Core.ViewModels.Responses.ClassroomTopic;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class ClassroomTopicService : ServiceBase<ClassroomTopic, ClassroomTopicRequest, ClassroomTopicResponse, GetAllClassroomTopicRequest>, IClassroomTopicService
    {
        private readonly IRepository<Topic> _topicRepository;
        private readonly IRepository<Classroom> _classroomRepository;

        public ClassroomTopicService(ICoreProvider coreProvider, IUnitOfWork unitOfWork, ITopicService topicService, IClassroomService classroomService) : base(coreProvider, unitOfWork)
        {
            _topicRepository = unitOfWork.GetRepositoryByEntityType<Topic>();
            _classroomRepository = unitOfWork.GetRepositoryByEntityType<Classroom>();
        }

        public async Task AssignTopicToClassroomAsync(Guid classroomId, AssignTopicToClassroomRequest request)
        {
            var topicsToAssign = await _topicRepository.Where(t => request.TopicIds.Contains(t.Id)).ToListAsync();
            var currentClassroom = await _classroomRepository.FindAsync(classroomId);
            var currentUserId = IdentityProvider.Identity.UserId;

            if (topicsToAssign.Count != request.TopicIds.Count)
                throw new DomainException("There are topics that do not exist!", ErrorCode.BadRequest);

            foreach (var topic in topicsToAssign)
            {
                if (topic.CreatedBy == currentUserId && currentClassroom.CreatedBy == currentUserId)
                {
                    var classroomTopic = new ClassroomTopic
                    {
                        ClassroomId = classroomId,
                        TopicId = topic.Id
                    };
                    await Repository.AddAsync(Mapper.Map<ClassroomTopic>(classroomTopic));
                }
                else throw new DomainException("You are not owner of this topic/classroom", ErrorCode.BadRequest);
            }

            await UnitOfWork.SaveChangesAsync();
        }

        public async Task<bool> RemoveClassroomFromTopicAsync(Guid classroomId, Guid topicId)
        {
            var existingClassroomTopic = await Repository.FirstOrDefaultAsync(c => c.ClassroomId == classroomId && c.TopicId == topicId);
            if (existingClassroomTopic is not null && existingClassroomTopic.CreatedBy == IdentityProvider.Identity.UserId)
            {
                await Repository.HardDeleteAsync(existingClassroomTopic);
                await UnitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}



