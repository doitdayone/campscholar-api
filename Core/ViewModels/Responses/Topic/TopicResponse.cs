using CleanBase.Core.ViewModels.Response.Base;
using Core.ViewModels.Responses.Problem;

namespace Core.ViewModels.Responses.Topic
{
    public class TopicResponse : EntityAuditResponseBase
    {
        public Guid AuthorId { get; set; }

        public string? Name { get; set; }

        public string? AuthorName { get; set; }

        public bool IsExamMode { get; set; }

        public int NumberOfProblems { get; set; }

        public ICollection<ProblemResponse>? Problems { get; set; }
    }
}
