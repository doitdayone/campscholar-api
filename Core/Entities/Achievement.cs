using CleanBase.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class Achievement : EntityNameAuditActive
    {
        [Required]
        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required]
        public string? Icon { get; set; }

        public virtual ICollection<UserAchievement>? UserAchievements { get; set; }
    }

    public class ScoreAchievement : Achievement
    {
        [Required]
        public int TotalScore { get; set; }
    }

    public class ContestAchievement : Achievement
    {
        [Required]
        public int ContestCount { get; set; }
    }
}
