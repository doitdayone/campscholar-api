namespace Core.ViewModels.Responses.Classroom
{
    public class ClassroomPreviewResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Semester { get; set; }
        public DateTime StartDate { get; set; }
        public int TotalStudent { get; set; }
        public int NumberOfTopic { get; set; }
        public double Progress { get; set; }
        public string? InstructorName { get; set; }
        public int TotalProblem { get; set; }
    }
}
