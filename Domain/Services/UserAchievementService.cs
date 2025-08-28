using AutoMapper;
using CleanBase.Core.Data.Repositories;
using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Services.Core.Base;
using Core.Entities;
using Core.Enums;
using Core.Services;
using Core.ViewModels.Requests.UserAchievement;
using Core.ViewModels.Responses.UserAchievement;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class UserAchievementService : ServiceBase<UserAchievement, UserAchievementRequest, UserAchievementResponse, GetAllUserAchievementRequest>, IUserAchievementService
    {
        private readonly IRepository<Achievement> _achievementRepository;
        private readonly IMapper _mapper; // Because this service need to map types not inheriting from CleanBase, so can not use built-in Mapper 

        public UserAchievementService(ICoreProvider coreProvider, IUnitOfWork unitOfWork, IMapper mapper)
            : base(coreProvider, unitOfWork)
        {
            _achievementRepository = UnitOfWork.GetRepositoryByEntityType<Achievement>();
            _mapper = mapper;
        }

        public async Task<List<UserAchievementResponse>> GetAchievementsByUserIdAsync(Guid userId)
        {
            var userAchievements = await Repository
                .Where(ua => ua.UserId == userId)
                .OrderByDescending(ua => ua.CreatedDate)
                .ToListAsync();

            var responseList = Mapper.Map<List<UserAchievementResponse>>(userAchievements);

            foreach (var response in responseList)
            {
                var achievement = await _achievementRepository.FindAsync(response.AchievementId);

                switch (response.Type)
                {
                    case AchievementType.Score:
                        response.Achievement = _mapper.Map<ScoreAchievementResponse>(achievement);
                        break;
                    case AchievementType.Contest:
                        response.Achievement = _mapper.Map<ContestAchievementResponse>(achievement);
                        break;
                }
            }

            return responseList;
        }
    }
}
