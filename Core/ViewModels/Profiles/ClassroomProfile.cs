using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Classroom;
using Core.ViewModels.Responses.Classroom;

namespace Core.ViewModels.Profiles
{
    public class ClassroomProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<ClassroomRequest, Classroom>();
            CreateMap<Classroom, ClassroomResponse>();
            CreateMap<Classroom, ClassroomWithStudentsPerfomanceResponse>();
            CreateMap<Classroom, ClassroomWithTopicsResponse>()
                .ForMember(dest => dest.Topics, opt =>
                            opt.MapFrom(src => src.ClassroomTopics!.Select(ct => ct.Topic)));
            CreateMap<ListResult<Classroom>, ListResult<ClassroomResponse>>().ForMember(dest => dest.Items,
                           opt => opt.MapFrom(src => src.Items.Select(c => new ClassroomResponse
                           {
                               Id = c.Id,
                               Name = c.Name
                           }).ToList()));
        }
    }
}
