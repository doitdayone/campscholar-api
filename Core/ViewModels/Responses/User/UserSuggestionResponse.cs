
namespace Core.ViewModels.Responses.User
{
    public class UserSuggestionResponse
    {
        public required string Name { get; set; }
        public required string Code { get; set; }
        public string? Email { get; set; }
    }
}
