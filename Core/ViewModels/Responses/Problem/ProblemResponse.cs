using CleanBase.Core.ViewModels.Response.Base;
using Core.Enums;
using Core.ViewModels.Responses.Category;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Responses.Problem
{
    public class ProblemResponse : EntityResponseBase
    {
        public string? Name { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DifficultyLevel DifficultyLevel { get; set; }

        public string ProblemFileName { get; set; } = string.Empty;

        public double? Point { get; set; }

        public Guid? TopicId { get; set; }

        public Guid? ContestId { get; set; }

        public string? TopicName { get; set; }

        public string? ContestName { get; set; }

        public string? CodeTemplate { get; set; }

        public bool IsPublic { get; set; }

        public Guid CreatedBy { get; set; }

        public List<CategoryResponse>? Categories { get; set; }

        public DateTime UpdatedDate { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ProblemType Type { get; set; }

        [NotMapped]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ResolvedStatus ResolvedStatus { get; set; } = ResolvedStatus.NotAttempted;

        /// <summary>
        /// Represents the initial state of the database before executing the SQL command.
        /// This value stores the schema and relationships between tables.
        /// </summary>
        public string? DatabaseState { get; set; }

        /// <summary>
        /// Represents the SQL command executed for creating the problem.
        /// This value contains SQL statements such as table creation and data manipulation.
        /// </summary>
        public string? SQLCommand { get; set; }

        /// <summary>
        /// Represents the SQL command executed for creating the problem.
        /// This value contains SQL statements such as table creation and data manipulation.
        /// </summary>
        public string? DataRecord { get; set; }

        public string? SQLSolution { get; set; }

        /// <summary>
        /// Represents the solution of the programing problem
        /// </summary>
        public string? ProgrammingSolution { get; set; }
    }
}
