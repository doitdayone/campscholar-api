using CleanBase.Core.ViewModels.Request.Base;
using Core.Enums;

namespace Core.ViewModels.Requests.UserAchievement
{
    public class UserAchievementRequest : EntityRequestBase
    {
        public Guid UserId { get; set; }
        public AchievementType Type { get; set; }
    }
}
