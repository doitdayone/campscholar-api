using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Topic;
using Core.ViewModels.Responses.Topic;

namespace Core.ViewModels.Profiles
{
    public class TopicProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<TopicRequest, Topic>();
            CreateMap<Topic, TopicResponse>()
                .ForMember(dest => dest.NumberOfProblems, opt => opt.MapFrom(src =>
                        src.Problems != null ? src.Problems.Count : 0))
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src =>
                        src.Author != null ? src.Author.Name : string.Empty));
            CreateMap<ListResult<Topic>, ListResult<TopicResponse>>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.Items.Select(p =>
                        new TopicResponse
                        {
                            AuthorName = p.Author != null ? p.Author.Name : string.Empty,
                            AuthorId = p.AuthorId,
                            Name = p.Name,
                            NumberOfProblems = p.Problems != null ? p.Problems.Count : 0,
                        })));
        }
    }
}
