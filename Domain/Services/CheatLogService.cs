using CleanBase.Core.Data.UnitOfWorks;
using CleanBase.Core.Domain.Domain.Services.GenericBase;
using CleanBase.Core.Domain.Exceptions;
using CleanBase.Core.Services.Core.Base;
using Core.Entities;
using Core.Services;
using Core.ViewModels.Requests.CheatLog;
using Core.ViewModels.Responses.CheatLog;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services
{
    public class CheatLogService : ServiceBase<CheatLog, CheatLogRequest, CheatLogResponse, GetAllCheatLogRequest>, ICheatLogService
    {
        public CheatLogService(ICoreProvider coreProvider, IUnitOfWork unitOfWork) : base(coreProvider, unitOfWork)
        {
        }

        public async Task<Guid> CreateOrUpdateAsync(CheatLogRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Violation))
                throw new DomainException("Violation should not be empty");

            CheatLog CheatLog;

            if (request.Id is not null)
            {
                CheatLog = await Repository.FindAsync(request.Id);
                if (CheatLog is not null)
                {
                    Mapper.Map(request, CheatLog);
                    await Repository.UpdateAsync(CheatLog);
                }
                await UnitOfWork.SaveChangesAsync();
            }
            else
            {
                CheatLog = Mapper.Map<CheatLog>(request);
                CheatLog.StudentId = IdentityProvider.Identity.UserId;
                await Repository.AddAsync(CheatLog);
                await UnitOfWork.SaveChangesAsync();
            }

            return CheatLog!.Id;
        }

        public async Task<CheatLogsByContestResponse> GetCheatLogsByContestAsync(Guid contestId)
        {
            var cheatLogs = await Repository
                .Where(cl => cl.ContestId == contestId)
                .Include(cl => cl.Student)
                .ToListAsync();

            var groupedLogs = cheatLogs
                .GroupBy(cl => new { cl.StudentId, cl.Student!.Name })
                .Select(group => new CheatLogByStudentResponse
                {
                    StudentId = group.Key.StudentId,
                    StudentName = group.Key.Name,
                    CheatLogs = group.Select(cl => Mapper.Map<CheatLogResponse>(cl)).ToList()
                })
                .ToList();

            return new CheatLogsByContestResponse
            {
                ContestId = contestId,
                Students = groupedLogs
            };
        }
    }
}
