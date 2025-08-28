using Core.Enums;

namespace Core.ViewModels.Requests.User
{
    public record CreateUserRequest(string Name, string Code, string Email, UserRole Role, string? InitialPassword = null);
}
