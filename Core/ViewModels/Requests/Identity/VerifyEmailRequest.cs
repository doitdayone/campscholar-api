namespace Core.ViewModels.Requests.Identity
{
    public record VerifyEmailRequest(string Email, string Token);
}
