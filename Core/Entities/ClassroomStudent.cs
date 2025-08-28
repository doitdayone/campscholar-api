using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class ClassroomStudent : EntityNameAuditActive
    {
        public Guid ClassroomId { get; set; }
        public Guid StudentId { get; set; }

        [ForeignKey(nameof(ClassroomId))]
        public virtual Classroom? Classroom { get; set; }

        [ForeignKey(nameof(StudentId))]
        public virtual User? Student { get; set; }
    }
}
