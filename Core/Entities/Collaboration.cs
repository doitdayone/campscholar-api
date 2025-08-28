using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Collaboration : EntityNameAuditActive
    {
        public Guid ContestId { get; set; }

        public Guid CollaboratorId { get; set; }

        [ForeignKey(nameof(ContestId))]
        public virtual Contest? Contest { get; set; }

        [ForeignKey(nameof(CollaboratorId))]
        public virtual User? Collaborator { get; set; }
    }
}
