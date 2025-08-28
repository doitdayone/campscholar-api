using CleanBase.Core.ViewModels.Response.Base;

namespace Core.ViewModels.Responses.CheatLog
{
    public class CheatLogResponse : EntityResponseBase
    {
        public Guid CheatLogId { get; set; }
        public string? Violation { get; set; }
        public string? Detail { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
