using CleanBase.Core.ViewModels.Response.Base;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.UserAchievement
{
    [JsonDerivedType(typeof(ScoreAchievementResponse))]
    [JsonDerivedType(typeof(ContestAchievementResponse))]
    public class AchievementResponse : EntityResponseBase
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
    }

    public class ScoreAchievementResponse : AchievementResponse
    {
        public int TotalScore { get; set; }
    }

    public class ContestAchievementResponse : AchievementResponse
    {
        public int ContestCount { get; set; }
    }
}
