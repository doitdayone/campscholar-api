using AutoMapper;
using CleanBase.Core.Domain.Generic;
using Core.Entities;
using Core.ViewModels.Requests.TeamInvolvement;
using Core.ViewModels.Responses.TeamInvolvement;

namespace Core.ViewModels.Profiles
{
    public class TeamInvolvementProfile : Profile
    {
        public TeamInvolvementProfile()
        {
            CreateMap<TeamInvolvementRequest, TeamInvolvement>()
                .ForMember(dest => dest.IsLeader, opt => opt.MapFrom(src => false)) 
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Core.Enums.TeamInvolvementStatus.Pending));

            CreateMap<TeamInvolvement, TeamInvolvementResponse>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.MemberCode, opt => opt.MapFrom(src => src.Member != null ? src.Member.Code : string.Empty))
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member != null ? src.Member.Name : "Unknown"));

            CreateMap<ListResult<TeamInvolvement>, ListResult<TeamInvolvementResponse>>();
        }
    }
}
