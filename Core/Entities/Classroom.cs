using CleanBase.Core.Entities;

namespace Core.Entities
{
    public class Classroom : EntityNameAuditActive
    {
        public virtual ICollection<ClassroomTopic>? ClassroomTopics { get; set; }
        public virtual ICollection<ClassroomStudent>? ClassroomStudents { get; set; }
    }
}
