using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Collaboration;
using Core.ViewModels.Responses.Collaboration;

namespace Core.ViewModels.Profiles
{
    public class CollaborationProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<CollaborationRequest, Collaboration>();
            CreateMap<Collaboration, CollaborationResponse>();
        }
    }
}