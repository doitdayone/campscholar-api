using CleanBase.Core.ViewModels.Request.Base;
using Core.Enums;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Requests.Contest
{
    public class ContestRequest : EntityRequestBase
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int TeamSize { get; set; }

        public DateTime RegistrationDeadline { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ContestParticipantType ParticipantType { get; set; }

        public string? LandingPageFileName { get; set; }
    }
}
