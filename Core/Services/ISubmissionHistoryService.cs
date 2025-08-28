using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses;
using Core.ViewModels.Responses.Submission;

namespace Core.Services
{
    public interface ISubmissionHistoryService
    {
        Task CreateSubmissionHistoryAsync(CreateSubmissionHistoryRequest request);
        Task RemoveLastIfExeedMaxHistoryNumberAsync(Guid userId, Guid problemId);
        Task<List<SubmissionHistoryResponse>> GetSubmissionHistoriesAsync(Guid userId, Guid problemId);
        Task<SubmissionHistoryResponse?> GetSubmissionHistoryByIdAsync(Guid id);
        Task<int> GetTotalSubmissionHistoryAsync();
        Task<List<DailyCount>> GetDailySubmissionsAsync(DateTime from, DateTime to);
        Task<List<StatisticResponse>> GetLanguageInsightsAsync(DateTime from, DateTime to);

    }
}
