using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses.Submission;

namespace Core.ViewModels.Profiles
{
    public class SubmissionProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<SubmissionRequest, Submission>();
            CreateMap<Submission, SubmissionResponse>();
            CreateMap<CreateSubmissionHistoryRequest, SubmissionHistory>();
            CreateMap<SubmissionHistory, SubmissionHistoryResponse>();
        }
    }
}
