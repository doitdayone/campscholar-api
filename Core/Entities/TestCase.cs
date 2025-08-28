using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class TestCase : EntityNameAuditActive
    {
        public Guid ProblemId { get; set; }

        public string? InputData { get; set; }

        public string? ExpectedOutput { get; set; }

        public bool IsPublic { get; set; }

        [ForeignKey(nameof(ProblemId))]
        public virtual Problem? Problem { get; set; }
    }
}
