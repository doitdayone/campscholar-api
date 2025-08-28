using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Grading;
using Core.ViewModels.Responses.Grading;

namespace Core.ViewModels.Profiles
{
    public class GradingProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<GradingRequest, Grading>();
            CreateMap<Grading, GradingResponse>();
            CreateMap<GradingResponse, GradingAfterExecuteResponse>();
        }
    }
}
