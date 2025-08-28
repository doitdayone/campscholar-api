using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.ViewModels.Requests.Contest;
using Core.ViewModels.Responses.Contest;
using Core.ViewModels.Responses.User;

namespace Core.ViewModels.Profiles
{
    public class ContestProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<ContestRequest, Contest>();

            CreateMap<Contest, ContestRespone>();

            CreateMap<ListResult<Contest>, ListResult<ContestRespone>>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(
                        src => src.Items.Select(c => new ContestRespone
                        {
                            Id = c.Id,
                            Name = c.Name!,
                            StartTime = c.StartTime,
                            EndTime = c.EndTime,
                            Status = c.Status.ToString(),
                            ContestAuthorId = c.ContestAuthorId,
                            TeamSize = c.TeamSize,
                            TotalProblems = c.Problems != null ? c.Problems.Count : 0,
                            RegistrationDeadline = c.RegistrationDeadline,
                            ParticipantType = c.ParticipantType,
                            LandingPageFileName = c.LandingPageFileName,
                            Author = c.Author != null ? new AuthorResponse
                            {
                                Id = c.Author.Id,
                                Name = c.Author.Name,
                            } : null,
                        })
                    ));
        }
    }
}
