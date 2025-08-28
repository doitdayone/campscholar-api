using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class UserAchievement : EntityNameAuditActive
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public AchievementType Type { get; set; }

        [Required]
        public Guid AchievementId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        [ForeignKey(nameof(AchievementId))]
        public virtual Achievement? Achievement { get; set; }
    }
}
