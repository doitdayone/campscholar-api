using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.ViewModels.Responses.UserAchievement
{
    public class UserAchievementResponse : EntityResponseBase
    {
        public Guid UserId { get; set; }
        public Guid AchievementId { get; set; }
        public AchievementType Type { get; set; }

        [NotMapped]
        public AchievementResponse? Achievement { get; set; }
    }
}
