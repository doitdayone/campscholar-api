using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.TestCase;
using Core.ViewModels.Responses.TestCase;

namespace Core.ViewModels.Profiles
{
    public class TestCaseProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<TestCaseRequest, TestCase>();
            CreateMap<TestCase, TestCaseResponse>();
        }
    }
}
