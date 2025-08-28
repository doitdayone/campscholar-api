using CleanBase.Core.Services.Core.Generic;
using Core.Entities;
using Core.ViewModels.Requests.CheatLog;
using Core.ViewModels.Responses.CheatLog;

namespace Core.Services
{
    public interface ICheatLogService : IServiceBase<CheatLog, CheatLogRequest, CheatLogResponse, GetAllCheatLogRequest>
    {
        public Task<Guid> CreateOrUpdateAsync(CheatLogRequest request);
        public Task<CheatLogsByContestResponse> GetCheatLogsByContestAsync(Guid contestId);
    }
}
