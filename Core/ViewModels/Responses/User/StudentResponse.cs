namespace Core.ViewModels.Responses.User
{
    public class StudentResponse
    {
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentCode { get; set; }
        public DateTime DateJoinClass { get; set; }
        public int NumberOfDoneProblem { get; set; }
    }
}
