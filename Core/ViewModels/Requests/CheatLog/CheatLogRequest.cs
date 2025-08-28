using CleanBase.Core.ViewModels.Request.Base;

namespace Core.ViewModels.Requests.CheatLog
{
    public class CheatLogRequest : EntityRequestBase
    {
        public required Guid ContestId { get; set; }

        public string? Violation { get; set; }

        public string? Detail { get; set; }
    }
}
