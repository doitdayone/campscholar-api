using AutoMapper;
using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.Submission;
using Core.ViewModels.Responses;
using Core.ViewModels.Responses.Submission;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class SubmissionHistoryService : ISubmissionHistoryService
    {
        private const int MaxSubmissionHistoryNumber = 5;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<SubmissionHistory> _repository;

        public SubmissionHistoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _repository = unitOfWork.GetRepositoryByEntityType<SubmissionHistory>();
        }

        public async Task CreateSubmissionHistoryAsync(CreateSubmissionHistoryRequest request)
        {
            var submissionHistory = _mapper.Map<SubmissionHistory>(request);
            await _repository.AddAsync(submissionHistory);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<SubmissionHistoryResponse>> GetSubmissionHistoriesAsync(Guid userId, Guid problemId)
        {
            var result = await (await _repository.GetAllAsync())
                            .Where(sh => sh.UserId == userId && sh.ProblemId == problemId)
                            .OrderByDescending(sh => sh.UpdatedDate)
                            .ToListAsync();
            return _mapper.Map<List<SubmissionHistoryResponse>>(result);
        }

        public async Task<SubmissionHistoryResponse?> GetSubmissionHistoryByIdAsync(Guid id)
        {
            return _mapper.Map<SubmissionHistoryResponse?>(await _repository.FirstOrDefaultAsync(sh => sh.Id == id));
        }

        public async Task RemoveLastIfExeedMaxHistoryNumberAsync(Guid userId, Guid problemId)
        {
            var submissionHistories = await (await _repository.GetAllAsync())
                                        .Where(sh => sh.UserId == userId && sh.ProblemId == problemId)
                                        .ToListAsync();

            if (submissionHistories.Count > MaxSubmissionHistoryNumber)
            {
                var lastSubmissionHistoryId = submissionHistories.OrderBy(sh => sh.CreatedDate).First().Id;
                await _repository.HardDeleteAsync(lastSubmissionHistoryId);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalSubmissionHistoryAsync()
        {
            return await (await _repository.GetAllAsync()).CountAsync();
        }
        public async Task<List<DailyCount>> GetDailySubmissionsAsync(DateTime from, DateTime to)
        {
            var all = await (await _repository.GetAllAsync())
                        .Where(sh => sh.CreatedDate.Date >= from.Date && sh.CreatedDate.Date <= to.Date)
                        .ToListAsync();

            return all
                .GroupBy(s => s.CreatedDate.Date)
                .Select(g => new DailyCount
                {
                    Date = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();
        }
        public async Task<List<StatisticResponse>> GetLanguageInsightsAsync(DateTime from, DateTime to)
        {
            var query = _repository
                .Where(x => x.CreatedDate >= from && x.CreatedDate <= to)
                .GroupBy(x => x.Language)
                .Select(g => new StatisticResponse
                {
                    Name = g.Key.ToString(),
                    Value = g.Count()
                });

            return await query.ToListAsync();
        }

    }
}