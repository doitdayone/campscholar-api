using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class ProblemCategory : EntityNameAuditActive
    {
        public Guid ProblemId { get; set; }

        public Guid CategoryId { get; set; }

        [ForeignKey(nameof(ProblemId))]
        public virtual Problem? Problem { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
    }
}