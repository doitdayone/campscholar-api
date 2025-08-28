using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Contest : EntityNameAuditActive
    {
        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public ContestStatus Status { get; set; }

        [Required]
        public Guid ContestAuthorId { get; set; }

        [Range(1, 5, ErrorMessage = "TeamSize must be between 1 and 5.")]
        public int TeamSize { get; set; }

        [Required]
        public DateTime RegistrationDeadline { get; set; }

        [Required]
        public ContestParticipantType ParticipantType { get; set; }

        public string? LandingPageFileName { get; set; }

        [ForeignKey(nameof(ContestAuthorId))]
        public virtual User? Author { get; set; }

        public virtual ICollection<ProblemInContest>? Problems { get; set; }

        public virtual ICollection<Team>? Teams { get; set; }

        public virtual ICollection<Collaboration>? Collaborations { get; set; }

        public virtual ICollection<CheatLog>? CheatLogs { get; set; }
    }
}