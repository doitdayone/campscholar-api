using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class User : IdentityUser<Guid>
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public required string Name { get; set; }

        [Required]
        [MaxLength(20, ErrorMessage = "Code cannot exceed 20 characters.")]
        public required string Code { get; set; }

        [MaxLength(250, ErrorMessage = "Avatar URL cannot exceed 250 characters.")]
        public string? AvatarUrl { get; set; }

        [MaxLength(160, ErrorMessage = "Bio cannot exceed 160 characters.")]
        public string? Bio { get; set; }

        public required string InitialPassword { get; set; }

        public int TotalProbliemScore { get; set; } = 0;

        public int TotalContestParticipated { get; set; } = 0;

        public int ProblemParticipationStreak { get; set; } = 0;

        public virtual ICollection<Contest>? CreatedContests { get; set; }

        public virtual ICollection<Topic>? Topics { get; set; }

        public virtual ICollection<TeamInvolvement>? TeamInvolvements { get; set; }

        public virtual ICollection<Submission>? Submissions { get; set; }

        public virtual ICollection<Grading>? Gradings { get; set; }

        public virtual ICollection<UserAchievement>? UserAchievements { get; set; }

        public virtual ICollection<ClassroomStudent>? ClassroomStudents { get; set; }

        public virtual ICollection<Collaboration>? Collaborations { get; set; }

        public virtual ICollection<CheatLog>? CheatLogs { get; set; }


        public virtual ICollection<NotificationMapping>? NotificationMappings { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
