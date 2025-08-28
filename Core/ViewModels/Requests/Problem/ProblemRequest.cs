using CleanBase.Core.ViewModels.Request.Base;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Core.ViewModels.Requests.Problem
{
    public class ProblemRequest : EntityRequestBase
    {
        public string? DifficultyLevel { get; set; }
        public string? CodeTemplate { get; set; }
        public bool IsPublic { get; set; }
        [NotMapped]
        public string? Prompt { get; set; }
        public string? Type { get; set; } 
        public List<Guid> CategoryIds { get; set; } = new List<Guid>();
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
        /// Represents the data record of the tables involved in the problem.
        /// This includes the table headers, types, and actual data.
        /// </summary>
        public string? DataRecord { get; set; }

        /// <summary>
        /// Represents the SQL command executed for returning the result of problem.
        /// The result will be compared to result of student.
        /// </summary>
        public string? SQLSolution { get; set; }

        /// <summary>
        /// Represents the solution of the programing problem
        /// </summary>
        public string? ProgrammingSolution { get; set; }
    }
}