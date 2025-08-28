using AutoMapper;
using CleanBase.Core.Domain.Generic;
using Core.Entities;
using Core.ViewModels.Requests.UserAchievement;
using Core.ViewModels.Responses.UserAchievement;

namespace Core.ViewModels.Profiles
{
    public class UserAchievementProfile : Profile
    {
        public UserAchievementProfile()
        {
            CreateMap<Achievement, AchievementResponse>();

            CreateMap<ScoreAchievement, ScoreAchievementResponse>();
            CreateMap<ContestAchievement, ContestAchievementResponse>();

            CreateMap<UserAchievementRequest, UserAchievement>();

            CreateMap<UserAchievement, UserAchievementResponse>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<ListResult<UserAchievement>, ListResult<UserAchievementResponse>>();
        }
    }
}
