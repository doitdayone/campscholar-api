using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Topic : EntityNameAuditActive
    {
        [Required]
        public Guid AuthorId { get; set; }

        [Required]
        public bool IsExamMode { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public virtual User? Author { get; set; }

        public virtual ICollection<ProblemInClassroom>? Problems { get; set; }

        public virtual ICollection<ClassroomTopic>? ClassroomTopics { get; set; }
    }
}
