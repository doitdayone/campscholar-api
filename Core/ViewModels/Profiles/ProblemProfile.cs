using CleanBase.Core.Domain.Generic;
using CleanBase.Core.ViewModels.Profiles;
using Core.Entities;
using Core.Enums;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Category;
using Core.ViewModels.Responses.Grading;
using Core.ViewModels.Responses.Problem;

namespace Core.ViewModels.Profiles
{
    public class ProblemProfile : ProfileBase
    {
        protected override void DefaultMapping()
        {
            CreateMap<ProblemRequest, Problem>()
                 .ForMember(dest => dest.DifficultyLevel,
                           opt => opt.MapFrom(src =>
                               string.IsNullOrEmpty(src.DifficultyLevel)
                                    ? DifficultyLevel.Easy
                                    : Enum.Parse<DifficultyLevel>(src.DifficultyLevel, true)))
                  .ForMember(dest => dest.Type,
                           opt => opt.MapFrom(src =>
                               string.IsNullOrEmpty(src.Type)
                                    ? ProblemType.PROGRAMMING_LANGUAGE
                                    : Enum.Parse<ProblemType>(src.Type, true)));
            CreateMap<Problem, ProblemResponse>()
                .ForMember(dest => dest.Categories,
                           opt => opt.MapFrom(src => src.Parent != null ? src.Parent!.ProblemCategories!.Select(pc => pc.Category) :
                                                                            src.ProblemCategories!.Select(pc => pc.Category)));

            CreateMap<ProblemInClassroom, ProblemResponse>()
                .ForMember(dest => dest.TopicName,
                            opt => opt.MapFrom(src => src.Topic != null ? src.Topic.Name : null))
                .ForMember(dest => dest.Categories,
                           opt => opt.MapFrom(src => src.Parent != null ? src.Parent!.ProblemCategories!.Select(pc => pc.Category) : null));

            CreateMap<ProblemInContest, ProblemResponse>()
                .ForMember(dest => dest.ContestName,
                           opt => opt.MapFrom(src => src.Contest != null ? src.Contest.Name : null))
                .ForMember(dest => dest.Categories,
                           opt => opt.MapFrom(src => src.Parent != null ? src.Parent!.ProblemCategories!.Select(pc => pc.Category) : null));

            CreateMap<Problem, ProblemInClassroom>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Problem, ProblemInContest>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<ListResult<Problem>, ListResult<ProblemResponse>>()
                .ForMember(dest => dest.Items,
                           opt => opt.MapFrom(src => src.Items.Select(p =>
                new ProblemResponse
                {
                    Name = p.Name,
                    DifficultyLevel = p.DifficultyLevel,
                    ProblemFileName = p.ProblemFileName ?? string.Empty,
                    Point = p.Point,
                    CodeTemplate = p.CodeTemplate,
                    IsPublic = p.IsPublic,
                    Categories = p.ParentId != null ? p.Parent!.ProblemCategories!.Select(pc =>
                                                            new CategoryResponse { Id = pc.Category!.Id, Name = pc.Category.Name }).ToList() :
                                                    p.ProblemCategories!.Select(pc =>
                                                            new CategoryResponse { Id = pc.Category!.Id, Name = pc.Category.Name }).ToList(),
                    UpdatedDate = p.UpdatedDate,
                    Type = p.Type,
                })));

            CreateMap<ListResult<ProblemInClassroom>, ListResult<ProblemResponse>>()
               .ForMember(dest => dest.Items,
                          opt => opt.MapFrom(src => src.Items.Select(p =>
               new ProblemResponse
               {
                   Name = p.Name,
                   DifficultyLevel = p.DifficultyLevel,
                   ProblemFileName = p.ProblemFileName ?? string.Empty,
                   Point = p.Point,
                   CodeTemplate = p.CodeTemplate,
                   IsPublic = p.IsPublic,
                   Categories = p.Parent != null ? p.Parent!.ProblemCategories!.Select(pc =>
                                                            new CategoryResponse { Id = pc.Category!.Id, Name = pc.Category.Name }).ToList() : null,
                   TopicId = p.TopicId,
                   TopicName = p.Topic != null ? p.Topic.Name : null,
                   UpdatedDate = p.UpdatedDate,
                   Type = p.Type,
               })));

            CreateMap<ListResult<ProblemInContest>, ListResult<ProblemResponse>>()
               .ForMember(dest => dest.Items,
                          opt => opt.MapFrom(src => src.Items.Select(p =>
               new ProblemResponse
               {
                   Name = p.Name,
                   DifficultyLevel = p.DifficultyLevel,
                   ProblemFileName = p.ProblemFileName ?? string.Empty,
                   Point = p.Point,
                   CodeTemplate = p.CodeTemplate,
                   IsPublic = p.IsPublic,
                   Categories = p.Parent != null ? p.Parent!.ProblemCategories!.Select(pc =>
                                                            new CategoryResponse { Id = pc.Category!.Id, Name = pc.Category.Name }).ToList() : null,
                   ContestId = p.ContestId,
                   ContestName = p.Contest != null ? p.Contest.Name : null,
                   UpdatedDate = p.UpdatedDate,
                   Type = p.Type,
               })));
            CreateMap<GradingResponse, GradingSQLAfterExecuteResponse>()
                .ForMember(dest => dest.SubmissionId, opt => opt.MapFrom(src => src.SubmissionId))
                .ForMember(dest => dest.GradedById, opt => opt.MapFrom(src => src.GradedById))
                .ForMember(dest => dest.GradingMethod, opt => opt.MapFrom(src => src.GradingMethod))
                .ForMember(dest => dest.Runtime, opt => opt.MapFrom(src => src.Runtime))
                .ForMember(dest => dest.Score, opt => opt.MapFrom(src => src.Score))
                .ForMember(dest => dest.Feedback, opt => opt.Ignore())
                .ForMember(dest => dest.Error, opt => opt.Ignore())
                .ForMember(dest => dest.Correct, opt => opt.Ignore())
                .ForMember(dest => dest.SubmissionCount, opt => opt.Ignore())
                .ForMember(dest => dest.TotalMemoryUsageInMB, opt => opt.Ignore())
                .ForMember(dest => dest.Reason, opt => opt.Ignore())
                .ForMember(dest => dest.TableName, opt => opt.Ignore())
                .ForMember(dest => dest.Headers, opt => opt.Ignore())
                .ForMember(dest => dest.ExpectedHeaders, opt => opt.Ignore())
                .ForMember(dest => dest.Result, opt => opt.Ignore())
                .ForMember(dest => dest.ExpectedResult, opt => opt.Ignore())

                .ReverseMap()
                .ForMember(dest => dest.IsPassed, opt => opt.Ignore());
        }
    }
}
