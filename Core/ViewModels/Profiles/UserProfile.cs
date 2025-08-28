using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Responses.User;

namespace Core.ViewModels.Profiles
{
    public class UserProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<User, UserResponse>();
            CreateMap<User, AccountResponse>();
            CreateMap<User, AuthorResponse>();           
        }
    }
}