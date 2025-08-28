
namespace Core.ViewModels.Responses.Contest
{
    public class ContestOverviewResponse
    {
        public List<StatusCount> StatusCounts { get; set; } = new();
        public List<MonthlyCount> MonthlyCounts { get; set; } = new();
    }

    public class StatusCount
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    public class MonthlyCount
    {
        public string Name { get; set; } = string.Empty;
        public int Contests { get; set; }
    }

}
