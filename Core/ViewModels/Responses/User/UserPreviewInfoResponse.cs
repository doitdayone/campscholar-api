namespace Core.ViewModels.Responses.User
{
    public class UserPreviewInfoResponse
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public required string Code { get; set; }
    }
}
