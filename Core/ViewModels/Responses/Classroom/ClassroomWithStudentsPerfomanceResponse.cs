namespace Core.ViewModels.Responses.Classroom
{
    public class ClassroomWithStudentsPerfomanceResponse
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }

        public int TotalSolvedProblems { get; set; }

        public int TotalAttemptedProblems { get; set; }

        public int TotalNotAttemptedProblems { get; set; }
    }
}
