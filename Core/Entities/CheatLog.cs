using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class CheatLog : EntityNameAuditActive
    {

        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid ContestId { get; set; }

        public string? Violation { get; set; }

        public string? Detail { get; set; }

        [ForeignKey(nameof(StudentId))]
        public virtual User? Student { get; set; }

        [ForeignKey(nameof(ContestId))]
        public virtual Contest? Contest { get; set; }
    }
}
