using CleanBase.Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class Problem : EntityNameAuditActive
    {
        public Guid? ParentId { get; set; }

        public DifficultyLevel DifficultyLevel { get; set; }

        /// <summary>
        /// Gets or sets the type of problem. 
        /// Possible values: "PROGRAMMING_LANGUAGE", "SQL".
        /// </summary>
        public ProblemType Type { get; set; }

        [MaxLength(255)]
        public string? ProblemFileName { get; set; }

        public string? CodeTemplate { get; set; }

        public bool IsPublic { get; set; }

        public double? Point { get; set; }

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

        [ForeignKey(nameof(ParentId))]
        public virtual Problem? Parent { get; set; }

        public virtual ICollection<ProblemCategory>? ProblemCategories { get; set; }

        public virtual ICollection<TestCase>? TestCases { get; set; }

        public virtual ICollection<Submission>? Submissions { get; set; }

        public virtual ICollection<ProblemInClassroom>? ProblemInClassrooms { get; set; }

        public virtual ICollection<ProblemInContest>? ProblemInContests { get; set; }
    }

    public class ProblemInClassroom : Problem
    {
        public Guid TopicId { get; set; }

        [ForeignKey(nameof(TopicId))]
        public virtual Topic? Topic { get; set; }
    }

    public class ProblemInContest : Problem
    {
        public Guid ContestId { get; set; }

        [ForeignKey(nameof(ContestId))]
        public virtual Contest? Contest { get; set; }
    }
}