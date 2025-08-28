using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.CheatLog;
using Core.ViewModels.Responses.CheatLog;

namespace Core.ViewModels.Profiles
{
    public class CheatLogProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<CheatLogRequest, CheatLog>();
            CreateMap<CheatLog, CheatLogResponse>().ForMember(dest => dest.CheatLogId, opt => opt.MapFrom(src => src.Id));
            CreateMap<ListResult<CheatLog>, ListResult<CheatLogResponse>>();
        }
    }
}
