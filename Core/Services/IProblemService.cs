using CleanBase.Core.Domain.Generic;
using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.Problem;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.Submission;

namespace Core.Services
{
    public interface IProblemService : IServiceBaseCore<Problem, ProblemRequest, GetAllProblemRequest>
    {
        Task<ProblemResponse> GetProblemByIdAsync(Guid id);
        Task<ListResult<ProblemResponse>> GetAllProblemsAsync(GetAllProblemRequest request);
        Task<ListResult<ProblemResponse>> GetAllProblemsByCategoryAsync(Guid categoryId, GetAllProblemRequest request);
        Task<ListResult<ProblemResponse>> GetAssignableProblemsForTopicAsync(Guid topicId, GetAllProblemRequest request);
        Task<ListResult<ProblemResponse>> GetAssignableProblemsForContestAsync(Guid contestId, GetAllProblemRequest request);
        Task<Guid> CreateOrUpdateProblemAsync(ProblemRequest request);
        Task<bool> DeActiveProblemAsync(Guid id);
        Task<ProblemAnalysicResponse> GetProblemsInteractionAnalysicByAuthorAsync(Guid authorId);
        Task<ProblemDifficultyResponse> GetProblemDifficultyDistributionByAuthorAsync(Guid authorId);
        Task<List<InteractionTrendResponse>> GetStudentInteractionTrendByAuthorAsync(Guid authorId);
        Task<List<ProblemResponse>> ImportProblemsToTopicAsync(Guid topicId, ImportProblemsRequest request);
        Task<bool> RemoveProblemFromTopicAsync(Guid topicId, Guid problemId);
        Task<List<ProblemResponse>> ImportProblemsToContestAsync(Guid contestId, ImportProblemsRequest request);
        Task<bool> RemoveProblemFromContestAsync(Guid contestId, Guid problemId);
        Task CreateSchemaAsync(ExcuteSQLRequest request);
        Task InsertDataAsync(ExcuteSQLRequest request);
        Task<List<PreviewProblemInContestResponse>> GetPreviewProblemsByContestAsync(Guid contestId, Guid? teamId = null);
        Task<List<StatisticResponse>> GetProblemDifficultyStatsAsync(DateTime from, DateTime to);

    }
}
