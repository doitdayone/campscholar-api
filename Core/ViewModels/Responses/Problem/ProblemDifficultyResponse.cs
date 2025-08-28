namespace Core.ViewModels.Responses.Problem
{
    public class ProblemDifficultyResponse
    {
        public ProblemDifficulty? EasyPercentage { get; set; }
        public ProblemDifficulty? MediumPercentage { get; set; }
        public ProblemDifficulty? HardPercentage { get; set; }
    }

    public class ProblemDifficulty
    {
        public double Percentage { get; set; }
        public double NumberOfItems { get; set; }
    }
}
