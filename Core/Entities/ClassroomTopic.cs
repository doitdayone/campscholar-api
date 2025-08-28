using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class ClassroomTopic : EntityNameAuditActive
    {
        public Guid ClassroomId { get; set; }
        public Guid TopicId { get; set; }

        [ForeignKey(nameof(ClassroomId))]
        public virtual Classroom? Classroom { get; set; }

        [ForeignKey(nameof(TopicId))]
        public virtual Topic? Topic { get; set; }
    }
}
