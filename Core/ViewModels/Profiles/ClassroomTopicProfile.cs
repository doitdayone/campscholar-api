using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.ClassroomTopic;
using Core.ViewModels.Responses.ClassroomTopic;

namespace Core.ViewModels.Profiles
{
    public class ClassroomTopicProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<ClassroomTopicRequest, ClassroomTopic>();
            CreateMap<ClassroomTopic, ClassroomTopicResponse>();
            CreateMap<ListResult<ClassroomTopic>, ListResult<ClassroomTopicResponse>>().ForMember(dest => dest.Items,
                           opt => opt.MapFrom(src => src.Items.Select(Classroom => new ClassroomTopicResponse
                           {
                               ClassroomId = Classroom.ClassroomId,
                               TopicId = Classroom.TopicId
                           }).ToList()));
        }
    }
}
