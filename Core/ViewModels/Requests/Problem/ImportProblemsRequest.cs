using System.ComponentModel.DataAnnotations;

namespace Core.ViewModels.Requests.Problem
{
    public class ImportProblemsRequest
    {
        public List<ProblemToImport> Problems { get; set; } = [];
    }

    public class ProblemToImport
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public double Point { get; set; }
    }
}