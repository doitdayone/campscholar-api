
namespace Core.ViewModels.Requests.User
{
    public class TopInstructorResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int ProblemsCreated { get; set; }
        public int ContestsOrganized { get; set; }
        public int ClassesManaged { get; set; }
    }

}
