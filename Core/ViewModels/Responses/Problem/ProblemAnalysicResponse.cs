using Core.ViewModels.Responses.Category;

namespace Core.ViewModels.Responses.Problem
{
    public class ProblemAnalysicResponse
    {
        public int? MyProblems { get; set; }
        public int? TotalProblems { get; set; }
        public int? MostAttemptedCount { get; set; }
        public string? MostAttemptedProblem { get; set; }
        public int? ActiveStudents { get; set; }
        public double? ActiveStudentsGrowth { get; set; }
        public CategoryResponse? PopularCategory { get; set; }
        public int? PopularCategoryAttempt { get; set; }
    }
}
