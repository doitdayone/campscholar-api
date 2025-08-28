using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Team;
using Core.ViewModels.Responses.Team;

namespace Core.ViewModels.Profiles
{
    public class TeamProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<TeamRequest, Team>();
            CreateMap<Team, TeamResponse>()
            .ForMember(dest => dest.LeaderId, opt => opt.MapFrom(src => src.LeaderId))
            .ForMember(dest => dest.ContestId, opt => opt.MapFrom(src => src.ContestId))
            .ForMember(dest => dest.ContestName, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.Name : string.Empty))
            .ForMember(dest => dest.TeamSize, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.TeamSize : 1))
            .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.StartTime : DateTime.MinValue))
            .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.EndTime : DateTime.MinValue))
            .ForMember(dest => dest.RegistrationDeadline, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.RegistrationDeadline : DateTime.MinValue))
            .ForMember(dest => dest.ContestStatus, opt => opt.MapFrom(src => src.Contest != null ? src.Contest.Status.ToString() : string.Empty))
            .ForMember(dest => dest.ContestRegistrationStatus, opt => opt.MapFrom(src => src.ContestRegistrationStatus.ToString()))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Involvements, opt => opt.MapFrom(src => src.TeamInvolvements));
            CreateMap<ListResult<Team>, ListResult<TeamResponse>>();
        }
    }
}
