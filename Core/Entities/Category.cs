using CleanBase.Core.Entities;

namespace Core.Entities
{
    public class Category : EntityNameAuditActive
    {
        public virtual ICollection<ProblemCategory>? ProblemCategories { get; set; }
    }
}