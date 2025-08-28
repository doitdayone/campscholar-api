using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using Core.ViewModels.Responses.Problem;
using Core.ViewModels.Responses.User;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Contest
{
    public class ContestRespone : EntityResponseBase
    {
        public required string Name { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public required string Status { get; set; }

        public Guid ContestAuthorId { get; set; }

        public int TeamSize { get; set; }

        public int TotalProblems { get; set; }

        public DateTime RegistrationDeadline { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ContestParticipantType ParticipantType { get; set; }

        public string? LandingPageFileName { get; set; }

        public AuthorResponse? Author { get; set; }

        public List<ProblemResponse>? Problems { get; set; }
    }
}
