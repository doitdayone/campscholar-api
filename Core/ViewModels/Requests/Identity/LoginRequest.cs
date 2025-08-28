namespace Core.ViewModels.Requests.Identity
{
    public class LoginRequest
    {
        public required string  Email { get; set; }
        public required string Password { get; set; }
        public bool IsRememmber { get; set; }
    }
}
